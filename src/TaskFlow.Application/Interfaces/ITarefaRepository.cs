using TaskFlow.Application.DTOs.Dashboard;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

/// <summary>Acesso às tarefas. Todas as consultas recebem o id do dono (RN06).</summary>
public interface ITarefaRepository
{
    Task<Tarefa?> ObterDoUsuarioAsync(Guid id, Guid usuarioId, CancellationToken ct = default);
    Task<IReadOnlyList<Tarefa>> ListarDoUsuarioAsync(Guid usuarioId, TarefaFiltro filtro, DateOnly hoje, CancellationToken ct = default);
    Task<ResumoResponse> ObterResumoAsync(Guid usuarioId, DateOnly hoje, CancellationToken ct = default);
    Task AdicionarAsync(Tarefa tarefa, CancellationToken ct = default);
    void Remover(Tarefa tarefa);
}
