using System.Text.Json.Serialization;
using TaskFlow.API.Security;
using TaskFlow.Application;
using TaskFlow.Application.Interfaces;
using TaskFlow.Infrastructure;
using TaskFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioAtual, UsuarioAtual>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        // Enums como texto no JSON: "Pendente", "Alta" em vez de 1, 3.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

await app.Services.InicializarBancoAsync();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
