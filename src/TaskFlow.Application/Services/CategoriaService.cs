using FluentValidation;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Services;

public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaResponse>> ListarAsync(CancellationToken ct = default);
    Task<CategoriaResponse> ObterAsync(Guid id, CancellationToken ct = default);
    Task<CategoriaResponse> CriarAsync(CategoriaRequest request, CancellationToken ct = default);
    Task<CategoriaResponse> AtualizarAsync(Guid id, CategoriaRequest request, CancellationToken ct = default);
    Task ExcluirAsync(Guid id, CancellationToken ct = default);
}

/// <summary>Casos de uso das categorias (RB10, RN15).</summary>
public class CategoriaService(
    ICategoriaRepository categorias,
    IUnitOfWork unitOfWork,
    IUsuarioAtual usuarioAtual,
    IDataHora dataHora,
    IValidator<CategoriaRequest> validator) : ICategoriaService
{
    public Task<IReadOnlyList<CategoriaResponse>> ListarAsync(CancellationToken ct = default) =>
        categorias.ListarDoUsuarioAsync(usuarioAtual.Id, ct);

    public async Task<CategoriaResponse> ObterAsync(Guid id, CancellationToken ct = default) =>
        await ParaRespostaAsync(await ObterCategoriaDoUsuarioAsync(id, ct), ct);

    public async Task<CategoriaResponse> CriarAsync(CategoriaRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        await GarantirNomeDisponivelAsync(request.Nome, null, ct);

        var categoria = new Categoria(usuarioAtual.Id, request.Nome, dataHora.AgoraUtc);
        await categorias.AdicionarAsync(categoria, ct);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        return new CategoriaResponse(categoria.Id, categoria.Nome, 0, categoria.CriadaEmUtc);
    }

    public async Task<CategoriaResponse> AtualizarAsync(Guid id, CategoriaRequest request, CancellationToken ct = default)
    {
        await validator.ValidateAndThrowAsync(request, ct);
        var categoria = await ObterCategoriaDoUsuarioAsync(id, ct);
        await GarantirNomeDisponivelAsync(request.Nome, id, ct);

        categoria.Renomear(request.Nome);
        await unitOfWork.SalvarAlteracoesAsync(ct);

        return await ParaRespostaAsync(categoria, ct);
    }

    /// <summary>RN15: uma categoria com tarefas não pode ser excluída.</summary>
    public async Task ExcluirAsync(Guid id, CancellationToken ct = default)
    {
        var categoria = await ObterCategoriaDoUsuarioAsync(id, ct);

        var quantidade = await categorias.ContarTarefasAsync(id, ct);
        if (quantidade > 0)
            throw new ConflictException(
                $"A categoria \"{categoria.Nome}\" tem {quantidade} tarefa(s) e não pode ser excluída. " +
                "Mova ou exclua as tarefas antes.");

        categorias.Remover(categoria);
        await unitOfWork.SalvarAlteracoesAsync(ct);
    }

    private async Task GarantirNomeDisponivelAsync(string nome, Guid? ignorarId, CancellationToken ct)
    {
        if (await categorias.NomeEmUsoAsync(usuarioAtual.Id, nome.Trim(), ignorarId, ct))
            throw new ConflictException($"Você já tem uma categoria chamada \"{nome.Trim()}\".");
    }

    private async Task<Categoria> ObterCategoriaDoUsuarioAsync(Guid id, CancellationToken ct) =>
        await categorias.ObterDoUsuarioAsync(id, usuarioAtual.Id, ct) ?? throw new NotFoundException("Categoria não encontrada.");

    private async Task<CategoriaResponse> ParaRespostaAsync(Categoria c, CancellationToken ct) =>
        new(c.Id, c.Nome, await categorias.ContarTarefasAsync(c.Id, ct), c.CriadaEmUtc);
}
