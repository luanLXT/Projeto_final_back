using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using TaskFlow.Application.Interfaces;
using TaskFlow.Infrastructure.Persistence;
using TaskFlow.Infrastructure.Persistence.Seed;
using TaskFlow.Infrastructure.Repositories;
using TaskFlow.Infrastructure.Security;
using TaskFlow.Infrastructure.Services;

namespace TaskFlow.Infrastructure;

/// <summary>Registra no container de injeção de dependência tudo o que a camada de infraestrutura oferece.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        AddBancoDeDados(services, configuration);
        AddAutenticacaoJwt(services, configuration);

        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IDataHora, DataHoraSistema>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ITarefaRepository, TarefaRepository>();
        services.AddScoped<ICategoriaRepository, CategoriaRepository>();

        services.AddScoped<DadosDemonstracao>();
        return services;
    }

    private static void AddBancoDeDados(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "A connection string 'DefaultConnection' não foi configurada. Veja o README (appsettings.Development.json ou .env).");

        services.AddDbContext<TaskFlowDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TaskFlowDbContext>());
    }

    private static void AddAutenticacaoJwt(IServiceCollection services, IConfiguration configuration)
    {
        var secao = configuration.GetSection(JwtSettings.Secao);
        var settings = secao.Get<JwtSettings>() ?? new JwtSettings();
        if (settings.Key.Length < JwtSettings.TamanhoMinimoChave)
            throw new InvalidOperationException(
                $"A chave 'Jwt:Key' precisa ter pelo menos {JwtSettings.TamanhoMinimoChave} caracteres. Veja o README.");

        services.Configure<JwtSettings>(secao);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // mantém "sub", "email" e "name" como estão no token
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = settings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = settings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero, // RN05: expira exatamente em 1 hora
                    NameClaimType = "name",
                };
            });
    }
}
