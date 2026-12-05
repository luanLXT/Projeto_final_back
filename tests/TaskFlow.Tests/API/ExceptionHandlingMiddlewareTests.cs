using System.Text.Json;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using TaskFlow.API.Middleware;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Tests.API;

public class ExceptionHandlingMiddlewareTests
{
    public static TheoryData<Exception, int> ExcecoesEStatus => new()
    {
        { new ValidationException([new ValidationFailure("Titulo", "obrigatório")]), 400 },
        { new BusinessRuleException("regra"), 400 },
        { new InvalidCredentialsException(), 401 },
        { new NotFoundException("Tarefa não encontrada."), 404 },
        { new ConflictException("duplicado"), 409 },
        { new AccountLockedException(DateTime.UtcNow.AddMinutes(15)), 423 },
        { new InvalidOperationException("detalhe interno secreto"), 500 },
    };

    [Theory(DisplayName = "Erros viram ProblemDetails com o código HTTP correto")]
    [MemberData(nameof(ExcecoesEStatus))]
    public async Task Excecao_EhConvertidaNoStatusCorreto(Exception excecao, int statusEsperado)
    {
        var (status, corpo) = await ExecutarAsync(excecao);

        status.Should().Be(statusEsperado);
        corpo.RootElement.GetProperty("status").GetInt32().Should().Be(statusEsperado);
    }

    [Fact(DisplayName = "Erro 500 não expõe detalhes internos")]
    public async Task ErroInesperado_NaoExpoeMensagemInterna()
    {
        var (_, corpo) = await ExecutarAsync(new InvalidOperationException("detalhe interno secreto"));

        corpo.RootElement.GetRawText().Should().NotContain("secreto");
    }

    [Fact(DisplayName = "Erro de validação lista os campos inválidos em 'errors'")]
    public async Task ErroDeValidacao_ListaCampos()
    {
        var (_, corpo) = await ExecutarAsync(new ValidationException([new ValidationFailure("Titulo", "O título é obrigatório.")]));

        corpo.RootElement.GetProperty("errors").GetProperty("titulo")[0].GetString()
            .Should().Be("O título é obrigatório.");
    }

    private static async Task<(int Status, JsonDocument Corpo)> ExecutarAsync(Exception excecao)
    {
        var services = new ServiceCollection().AddLogging().AddProblemDetails().BuildServiceProvider();
        var contexto = new DefaultHttpContext { RequestServices = services };
        contexto.Response.Body = new MemoryStream();

        var middleware = new ExceptionHandlingMiddleware(
            _ => throw excecao,
            services.GetRequiredService<Microsoft.AspNetCore.Http.IProblemDetailsService>(),
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(contexto);

        contexto.Response.Body.Position = 0;
        return (contexto.Response.StatusCode, await JsonDocument.ParseAsync(contexto.Response.Body));
    }
}
