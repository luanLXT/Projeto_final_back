using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskFlow.Infrastructure.Persistence.Seed;

namespace TaskFlow.Infrastructure.Persistence;

public static class InicializadorBanco
{
    /// <summary>Aplica as migrations pendentes e, se configurado, cria os dados de demonstração.</summary>
    public static async Task InicializarBancoAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TaskFlowDbContext>();
        await db.Database.MigrateAsync();

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        if (configuration.GetValue<bool>("App:CriarDadosDemo"))
            await scope.ServiceProvider.GetRequiredService<DadosDemonstracao>().CriarAsync();
    }
}
