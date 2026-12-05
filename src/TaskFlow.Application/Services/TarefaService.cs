using FluentValidation;
using Microsoft.Extensions.Logging;
using TaskFlow.Application.DTOs.Tarefas;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

public interface ITarefaService
{
    Task<IReadOnlyList<TarefaResponse>> ListarAsync(TarefaFiltro filtro, CancellationToken ct = default);
    Task<TarefaResponse> ObterAsync(Guid id, CancellationToken ct = default);
    Task<TarefaResponse> CriarAsync(CriarTarefaRequest request, CancellationToken ct = default);
    Task<TarefaResponse> AtualizarAsync(Guid id, AtualizarTarefaRequest request, CancellationToken ct = default);
    Task<TarefaResponse> AlterarStatusAsync(Guid id, AlterarStatusRequest request, CancellationToken ct = default);
    Task ExcluirAsync(Guid id, CancellationToken ct = default);
}

/// <summary>
/// Casos de uso das tarefas (RB03 a RB09). Toda busca usa o id do usuário logado,
/// então a tarefa de outra pessoa simplesmente "não existe" para quem pede (RN06 → 404).
/// </summary>
public class TarefaService(
    ITarefaRepository tarefas,
    ICategoriaRepository categorias,
    IUnitOfWork unitOfWork,
    IUsuarioAtual usuarioAtual,
    IDataHora dataHora,
    IValidator<CriarTarefaRequest> criarValidator,
    IValidator<AtualizarTarefaRequest> atualizarValidator,
    IValidator<AlterarStatusRequest> statusValidator,
    ILogger<TarefaService> logger) : ITarefaService
{
    public async Task<IReadOnlyList<TarefaResponse>> ListarAsync(TarefaFiltro filtro, CancellationToken ct = default)
    {
        var hoje = dataHora.Hoje;
        var lista = await tarefas.ListarDoUsuarioAsync(usuarioAtual.Id, filtro, hoje, ct);
        return lista.Select(t => TarefaResponse.De(t, hoje)).ToList();
    }

    public async Task<TarefaResponse> ObterAsync(Guid id, CancellationToken ct = default) =>
        ParaResposta(await ObterTarefaDoUsuarioAsync(id, ct));

    public async Task<TarefaResponse> CriarAsync(CriarTarefaRequest request, CancellationToken ct = default)
    {
        await criarValidator.ValidateAndThrowAsync(request, ct);
        await GarantirCategoriaDoUsuarioAsync(request.CategoriaId, ct);

        var tarefa = new Tarefa(
            usuarioAtual.Id, request.Titulo, request.Descricao, request.Prioridade,
            request.DataVencimento, request.CategoriaId, dataHora.AgoraUtc, dataHora.Hoje);

        await tarefas.AdicionarAsync(tarefa, ct);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        logger.LogInformation("Tarefa {TarefaId} criada pelo usuário {UsuarioId}.", tarefa.Id, usuarioAtual.Id);
        return ParaResposta(tarefa);
    }

    public async Task<TarefaResponse> AtualizarAsync(Guid id, AtualizarTarefaRequest request, CancellationToken ct = default)
    {
        await atualizarValidator.ValidateAndThrowAsync(request, ct);
        var tarefa = await ObterTarefaDoUsuarioAsync(id, ct);
        await GarantirCategoriaDoUsuarioAsync(request.CategoriaId, ct);

        tarefa.Editar(request.Titulo, request.Descricao, request.Prioridade,
            request.DataVencimento, request.CategoriaId, dataHora.AgoraUtc);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        return ParaResposta(tarefa);
    }

    public async Task<TarefaResponse> AlterarStatusAsync(Guid id, AlterarStatusRequest request, CancellationToken ct = default)
    {
        await statusValidator.ValidateAndThrowAsync(request, ct);
        var tarefa = await ObterTarefaDoUsuarioAsync(id, ct);

        tarefa.AlterarStatus(request.Status, dataHora.AgoraUtc);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        logger.LogInformation("Tarefa {TarefaId} mudou para {Status}.", tarefa.Id, tarefa.Status);
        return ParaResposta(tarefa);
    }

    /// <summary>RN14: a exclusão é definitiva (a confirmação é pedida na tela).</summary>
    public async Task ExcluirAsync(Guid id, CancellationToken ct = default)
    {
        var tarefa = await ObterTarefaDoUsuarioAsync(id, ct);
        tarefas.Remover(tarefa);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        logger.LogInformation("Tarefa {TarefaId} excluída pelo usuário {UsuarioId}.", id, usuarioAtual.Id);
    }

    private async Task<Tarefa> ObterTarefaDoUsuarioAsync(Guid id, CancellationToken ct) =>
        await tarefas.ObterDoUsuarioAsync(id, usuarioAtual.Id, ct) ?? throw new NotFoundException("Tarefa não encontrada.");

    private async Task GarantirCategoriaDoUsuarioAsync(Guid? categoriaId, CancellationToken ct)
    {
        if (categoriaId is null) return;

        _ = await categorias.ObterDoUsuarioAsync(categoriaId.Value, usuarioAtual.Id, ct)
            ?? throw new NotFoundException("Categoria não encontrada.");
    }

    private TarefaResponse ParaResposta(Tarefa tarefa) => TarefaResponse.De(tarefa, dataHora.Hoje);
}
