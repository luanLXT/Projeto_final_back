using Microsoft.Extensions.Logging.Abstractions;
using TaskFlow.Application.Services;
using TaskFlow.Application.Validators;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Repositories;
using TaskFlow.Tests.Fakes;

namespace TaskFlow.Tests.Integracao;

/// <summary>
/// Monta os serviços reais (com repositórios e EF Core de verdade) sobre um banco SQLite em memória,
/// com dois usuários cadastrados: Ana e Bruno.
/// </summary>
public sealed class CenarioComDoisUsuarios : IDisposable
{
    private readonly BancoEmMemoria _banco = new();

    public DataHoraFixa DataHora { get; } = new();
    public UsuarioAtualFake UsuarioLogado { get; } = new();
    public Usuario Ana { get; }
    public Usuario Bruno { get; }
    public TarefaService Tarefas { get; }
    public CategoriaService Categorias { get; }
    public DashboardService Dashboard { get; }

    public CenarioComDoisUsuarios()
    {
        Ana = new Usuario("Ana", "ana@exemplo.com", "hash", DataHora.AgoraUtc);
        Bruno = new Usuario("Bruno", "bruno@exemplo.com", "hash", DataHora.AgoraUtc);
        _banco.Db.Usuarios.AddRange(Ana, Bruno);
        _banco.Db.SaveChanges();

        var db = _banco.Db;
        var tarefaRepo = new TarefaRepository(db);
        var categoriaRepo = new CategoriaRepository(db);

        Tarefas = new TarefaService(
            tarefaRepo, categoriaRepo, db, UsuarioLogado, DataHora,
            new CriarTarefaRequestValidator(DataHora), new AtualizarTarefaRequestValidator(),
            new AlterarStatusRequestValidator(), NullLogger<TarefaService>.Instance);
        Categorias = new CategoriaService(categoriaRepo, db, UsuarioLogado, DataHora, new CategoriaRequestValidator());
        Dashboard = new DashboardService(tarefaRepo, UsuarioLogado, DataHora);
    }

    public void LogarComo(Usuario usuario) => UsuarioLogado.Id = usuario.Id;

    public void Dispose() => _banco.Dispose();
}
