using System.Text.Json.Nodes;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;
using TaskFlow.Application.DTOs.Auth;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Application.DTOs.Usuarios;

namespace TaskFlow.API.Swagger;

/// <summary>Preenche o Swagger com exemplos prontos de requisição, para testar com um clique.</summary>
public class ExemplosSchemaFilter : ISchemaFilter
{
    private static readonly Dictionary<Type, Func<JsonNode>> Exemplos = new()
    {
        [typeof(RegistrarUsuarioRequest)] = () => new JsonObject
        {
            ["nome"] = "Maria Silva",
            ["email"] = "maria@exemplo.com",
            ["senha"] = "Senha123",
        },
        [typeof(LoginRequest)] = () => new JsonObject
        {
            ["email"] = "demo@taskflow.com",
            ["senha"] = "Demo1234",
        },
        [typeof(AtualizarPerfilRequest)] = () => new JsonObject
        {
            ["nome"] = "Usuário Demo",
            ["email"] = "demo@taskflow.com",
            ["senhaAtual"] = null,
            ["novaSenha"] = null,
        },
        [typeof(CriarTarefaRequest)] = () => new JsonObject
        {
            ["titulo"] = "Estudar para a prova de Engenharia de Software",
            ["descricao"] = "Capítulos 3 a 5 e lista de exercícios.",
            ["prioridade"] = "Alta",
            ["dataVencimento"] = DateOnly.FromDateTime(DateTime.Today.AddDays(7)).ToString("yyyy-MM-dd"),
            ["categoriaId"] = null,
        },
        [typeof(AtualizarTarefaRequest)] = () => new JsonObject
        {
            ["titulo"] = "Estudar para a prova de Engenharia de Software",
            ["descricao"] = "Capítulos 3 a 6.",
            ["prioridade"] = "Media",
            ["dataVencimento"] = DateOnly.FromDateTime(DateTime.Today.AddDays(10)).ToString("yyyy-MM-dd"),
            ["categoriaId"] = null,
        },
        [typeof(AlterarStatusRequest)] = () => new JsonObject { ["status"] = "EmAndamento" },
        [typeof(CategoriaRequest)] = () => new JsonObject { ["nome"] = "Faculdade" },
    };

    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is OpenApiSchema concreto && Exemplos.TryGetValue(context.Type, out var criarExemplo))
            concreto.Examples = [criarExemplo()];
    }
}
