using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Dashboard;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class TarefaRepository(TaskFlowDbContext db) : ITarefaRepository
{
    public Task<Tarefa?> ObterDoUsuarioAsync(Guid id, Guid usuarioId, CancellationToken ct = default) =>
        db.Tarefas
            .Include(t => t.Categoria)
            .FirstOrDefaultAsync(t => t.Id == id && t.UsuarioId == usuarioId, ct);

    public async Task<IReadOnlyList<Tarefa>> ListarDoUsuarioAsync(
        Guid usuarioId, TarefaFiltro filtro, DateOnly hoje, CancellationToken ct = default)
    {
        var consulta = db.Tarefas
            .AsNoTracking()
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId);

        consulta = AplicarFiltros(consulta, filtro, hoje);
        consulta = AplicarOrdenacao(consulta, filtro);

        return await consulta.ToListAsync(ct);
    }

    public async Task<ResumoResponse> ObterResumoAsync(Guid usuarioId, DateOnly hoje, CancellationToken ct = default)
    {
        var doUsuario = db.Tarefas.Where(t => t.UsuarioId == usuarioId);

        var porStatus = await doUsuario
            .GroupBy(t => t.Status)
            .Select(g => new { Status = g.Key, Quantidade = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Quantidade, ct);

        var atrasadas = await doUsuario.CountAsync(EstaAtrasada(hoje), ct);

        int Contar(StatusTarefa status) => porStatus.GetValueOrDefault(status);

        return new ResumoResponse(
            Total: porStatus.Values.Sum(),
            Pendentes: Contar(StatusTarefa.Pendente),
            EmAndamento: Contar(StatusTarefa.EmAndamento),
            Concluidas: Contar(StatusTarefa.Concluida),
            Atrasadas: atrasadas);
    }

    public async Task AdicionarAsync(Tarefa tarefa, CancellationToken ct = default) =>
        await db.Tarefas.AddAsync(tarefa, ct);

    public void Remover(Tarefa tarefa) => db.Tarefas.Remove(tarefa);

    /// <summary>RN12 traduzida para SQL: vencimento no passado e status diferente de Concluída.</summary>
    private static Expression<Func<Tarefa, bool>> EstaAtrasada(DateOnly hoje) =>
        t => t.Status != StatusTarefa.Concluida && t.DataVencimento != null && t.DataVencimento < hoje;

    private static IQueryable<Tarefa> AplicarFiltros(IQueryable<Tarefa> consulta, TarefaFiltro filtro, DateOnly hoje)
    {
        if (filtro.Status is { } status)
            consulta = consulta.Where(t => t.Status == status);

        if (filtro.Prioridade is { } prioridade)
            consulta = consulta.Where(t => t.Prioridade == prioridade);

        if (filtro.CategoriaId is { } categoriaId)
            consulta = consulta.Where(t => t.CategoriaId == categoriaId);

        if (filtro.Atrasadas is true)
            consulta = consulta.Where(EstaAtrasada(hoje));
        else if (filtro.Atrasadas is false)
            consulta = consulta.Where(t => !(t.Status != StatusTarefa.Concluida && t.DataVencimento != null && t.DataVencimento < hoje));

        return consulta;
    }

    private static IQueryable<Tarefa> AplicarOrdenacao(IQueryable<Tarefa> consulta, TarefaFiltro filtro)
    {
        var desc = filtro.Direcao == DirecaoOrdenacao.Desc;

        return filtro.OrdenarPor switch
        {
            // Prioridade é gravada como texto; o "peso" garante a ordem Baixa < Media < Alta.
            OrdenarTarefasPor.Prioridade => (desc
                    ? consulta.OrderByDescending(PesoPrioridade)
                    : consulta.OrderBy(PesoPrioridade))
                .ThenBy(t => t.DataVencimento == null).ThenBy(t => t.DataVencimento),

            OrdenarTarefasPor.Criacao => desc
                ? consulta.OrderByDescending(t => t.CriadaEmUtc)
                : consulta.OrderBy(t => t.CriadaEmUtc),

            // Vencimento: tarefas sem prazo sempre no fim da lista.
            _ => (desc
                    ? consulta.OrderBy(t => t.DataVencimento == null).ThenByDescending(t => t.DataVencimento)
                    : consulta.OrderBy(t => t.DataVencimento == null).ThenBy(t => t.DataVencimento))
                .ThenByDescending(PesoPrioridade),
        };
    }

    private static readonly Expression<Func<Tarefa, int>> PesoPrioridade =
        t => t.Prioridade == Prioridade.Alta ? 3 : t.Prioridade == Prioridade.Media ? 2 : 1;
}
