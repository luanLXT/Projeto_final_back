using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace TaskFlow.API.Swagger;

public static class ConfiguracaoSwagger
{
    private const string EsquemaJwt = "Bearer";

    /// <summary>Swagger com comentários XML, exemplos e o botão "Authorize" para o token JWT.</summary>
    public static IServiceCollection AddSwaggerTaskFlow(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TaskFlow API",
                Version = "v1",
                Description =
                    "API do Sistema de Gerenciamento de Tarefas.\n\n" +
                    "**Como testar:** faça login em `POST /api/auth/login` (usuário demo: `demo@taskflow.com` / `Demo1234`), " +
                    "copie o `token` da resposta, clique em **Authorize** e cole o token.",
            });

            options.AddSecurityDefinition(EsquemaJwt, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Cole somente o token (sem a palavra Bearer).",
            });
            options.OperationFilter<CadeadoNosEndpointsProtegidos>();
            options.SchemaFilter<ExemplosSchemaFilter>();

            foreach (var xml in Directory.GetFiles(AppContext.BaseDirectory, "TaskFlow.*.xml"))
                options.IncludeXmlComments(xml, includeControllerXmlComments: true);
        });

        return services;
    }

    /// <summary>Mostra o cadeado (e envia o token) apenas nos endpoints que exigem login.</summary>
    private sealed class CadeadoNosEndpointsProtegidos : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var metadados = context.ApiDescription.ActionDescriptor.EndpointMetadata;
            var exigeLogin = metadados.OfType<IAuthorizeData>().Any() && !metadados.OfType<IAllowAnonymous>().Any();
            if (!exigeLogin) return;

            operation.Security ??= [];
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(EsquemaJwt, context.Document)] = [],
            });
        }
    }
}
