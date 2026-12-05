using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.API.Middleware;

/// <summary>
/// Captura qualquer exceção lançada durante a requisição e a converte em uma resposta
/// ProblemDetails (RFC 9457), com o código HTTP adequado e uma mensagem clara.
/// Erros inesperados viram 500 sem expor detalhes internos.
/// </summary>
public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    IProblemDetailsService problemDetailsService,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private const string UniqueViolation = "23505";

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var problem = CriarProblemDetails(ex);
            Registrar(ex, problem.Status!.Value, context);

            context.Response.StatusCode = problem.Status.Value;
            await problemDetailsService.WriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = problem,
                Exception = ex,
            });
        }
    }

    private static ProblemDetails CriarProblemDetails(Exception ex) => ex switch
    {
        ValidationException v => CriarErroDeValidacao(v),
        BusinessRuleException => Criar(StatusCodes.Status400BadRequest, "Regra de negócio violada", ex.Message),
        InvalidCredentialsException => Criar(StatusCodes.Status401Unauthorized, "Não autorizado", ex.Message),
        UnauthorizedAccessException => Criar(StatusCodes.Status401Unauthorized, "Não autorizado", ex.Message),
        NotFoundException => Criar(StatusCodes.Status404NotFound, "Recurso não encontrado", ex.Message),
        ConflictException => Criar(StatusCodes.Status409Conflict, "Conflito", ex.Message),
        DbUpdateException { InnerException: PostgresException { SqlState: UniqueViolation } } =>
            Criar(StatusCodes.Status409Conflict, "Conflito", "Já existe um registro com estes dados."),
        AccountLockedException locked => CriarContaBloqueada(locked),
        _ => Criar(StatusCodes.Status500InternalServerError, "Erro interno",
            "Ocorreu um erro inesperado. Tente novamente mais tarde."),
    };

    private static ProblemDetails Criar(int status, string titulo, string detalhe) =>
        new() { Status = status, Title = titulo, Detail = detalhe };

    /// <summary>400 com a lista de campos inválidos: { "errors": { "campo": ["mensagem"] } }.</summary>
    private static ProblemDetails CriarErroDeValidacao(ValidationException ex)
    {
        var erros = ex.Errors
            .GroupBy(e => ParaCamelCase(e.PropertyName))
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        return ErrosDeValidacao.CriarProblemDetails(erros);
    }

    private static ProblemDetails CriarContaBloqueada(AccountLockedException ex)
    {
        var problem = Criar(StatusCodes.Status423Locked, "Conta bloqueada", ex.Message);
        problem.Extensions["bloqueadoAteUtc"] = ex.BloqueadoAteUtc;
        return problem;
    }

    private void Registrar(Exception ex, int status, HttpContext context)
    {
        var rota = $"{context.Request.Method} {context.Request.Path}";

        if (status >= StatusCodes.Status500InternalServerError)
            logger.LogError(ex, "Erro não tratado em {Rota}.", rota);
        else
            logger.LogWarning("{Rota} respondeu {Status}: {Mensagem}", rota, status, ex.Message);
    }

    private static string ParaCamelCase(string nome) =>
        string.IsNullOrEmpty(nome) ? nome : char.ToLowerInvariant(nome[0]) + nome[1..];
}
