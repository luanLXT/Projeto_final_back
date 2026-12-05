using System.Text.Json.Serialization;
using TaskFlow.API.Middleware;
using TaskFlow.API.Security;
using TaskFlow.API.Swagger;
using TaskFlow.Application;
using TaskFlow.Application.Interfaces;
using TaskFlow.Infrastructure;
using TaskFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Camadas da aplicação (injeção de dependência)
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioAtual, UsuarioAtual>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        // Enums como texto no JSON: "Pendente", "Alta" em vez de 1, 3.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = ErrosDeValidacao.RespostaParaModelStateInvalido);

// Respostas de erro padronizadas (ProblemDetails) com o traceId para rastrear nos logs
builder.Services.AddProblemDetails(options =>
    options.CustomizeProblemDetails = ctx =>
        ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier);

builder.Services.AddSwaggerTaskFlow();

var app = builder.Build();

await app.Services.InicializarBancoAsync();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStatusCodePages(); // 401/403/404 sem corpo também viram ProblemDetails

// Front-end (HTML, CSS e JS puro em wwwroot): "/" abre o index.html (tela de login)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "TaskFlow API";
    options.EnablePersistAuthorization(); // mantém o token ao recarregar a página
});

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

