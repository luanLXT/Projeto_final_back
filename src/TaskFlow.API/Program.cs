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
builder.Services.AddControllers();

var app = builder.Build();

await app.Services.InicializarBancoAsync();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
