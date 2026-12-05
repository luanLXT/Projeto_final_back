using TaskFlow.Application.DTOs.Dashboard;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Application.Services;

public interface IDashboardService
{
    Task<ResumoResponse> ObterResumoAsync(CancellationToken ct = default);
}

/// <summary>Resumo do painel do usuário logado (RB11).</summary>
public class DashboardService(ITarefaRepository tarefas, IUsuarioAtual usuarioAtual, IDataHora dataHora) : IDashboardService
{
    public Task<ResumoResponse> ObterResumoAsync(CancellationToken ct = default) =>
        tarefas.ObterResumoAsync(usuarioAtual.Id, dataHora.Hoje, ct);
}
