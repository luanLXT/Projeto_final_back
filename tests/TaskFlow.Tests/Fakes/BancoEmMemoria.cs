using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Tests.Fakes;

/// <summary>
/// Banco SQLite em memória com o mesmo DbContext e os mesmos mapeamentos da aplicação.
/// Permite testar consultas reais (filtros por usuário, contagens) sem depender do Docker.
/// </summary>
public sealed class BancoEmMemoria : IDisposable
{
    private readonly SqliteConnection _conexao = new("DataSource=:memory:");

    public TaskFlowDbContext Db { get; }

    public BancoEmMemoria()
    {
        _conexao.Open();
        var options = new DbContextOptionsBuilder<TaskFlowDbContext>().UseSqlite(_conexao).Options;
        Db = new TaskFlowDbContext(options);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _conexao.Dispose();
    }
}
