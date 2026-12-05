using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace TaskFlow.API.Middleware;

/// <summary>
/// Monta o mesmo formato de erro 400 tanto para as validações do FluentValidation quanto para
/// os erros que o ASP.NET detecta antes (JSON malformado, enum inexistente, corpo vazio).
/// </summary>
public static class ErrosDeValidacao
{
    public static ProblemDetails CriarProblemDetails(IDictionary<string, string[]> erros)
    {
        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Dados inválidos",
            Detail = "Um ou mais campos não passaram na validação.",
        };
        problem.Extensions["errors"] = erros;
        return problem;
    }

    /// <summary>Substitui a resposta automática do [ApiController], que vem em inglês e expõe nomes internos.</summary>
    public static IActionResult RespostaParaModelStateInvalido(ActionContext context)
    {
        var temErroDeJson = context.ModelState.Keys.Any(k => k.StartsWith('$'));
        var erros = new Dictionary<string, string[]>();

        foreach (var (chave, entrada) in context.ModelState)
        {
            if (entrada.ValidationState != ModelValidationState.Invalid) continue;

            if (chave.StartsWith('$'))
                erros[NomeDoCampo(chave)] = ["Valor inválido para este campo. Confira o formato e os valores aceitos."];
            else if (!temErroDeJson)
                erros[NomeDoCampo(chave)] = entrada.Errors.Select(TraduzirErro).ToArray();
        }

        var problem = CriarProblemDetails(erros);
        problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    }

    /// <summary>"$.prioridade" → "prioridade"; "request" (corpo inteiro) → "body".</summary>
    private static string NomeDoCampo(string chave)
    {
        var nome = chave.TrimStart('$').TrimStart('.');
        return string.IsNullOrEmpty(nome) || nome == "request" ? "body" : nome;
    }

    private static string TraduzirErro(ModelError erro) =>
        erro.ErrorMessage.Contains("required", StringComparison.OrdinalIgnoreCase)
            ? "O corpo da requisição é obrigatório."
            : "Valor inválido.";
}
