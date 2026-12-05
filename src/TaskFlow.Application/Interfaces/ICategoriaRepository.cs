using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

/// <summary>Acesso às categorias. Todas as consultas recebem o id do dono (RN06).</summary>
public interface ICategoriaRepository
{
    Task<Categoria?> ObterDoUsuarioAsync(Guid id, Guid usuarioId, CancellationToken ct = default);
    Task<IReadOnlyList<CategoriaResponse>> ListarDoUsuarioAsync(Guid usuarioId, CancellationToken ct = default);

    /// <summary>RN15: verifica se o usuário já tem outra categoria com este nome (sem diferenciar maiúsculas).</summary>
    Task<bool> NomeEmUsoAsync(Guid usuarioId, string nome, Guid? ignorarCategoriaId = null, CancellationToken ct = default);

    Task<int> ContarTarefasAsync(Guid categoriaId, CancellationToken ct = default);
    Task AdicionarAsync(Categoria categoria, CancellationToken ct = default);
    void Remover(Categoria categoria);
}
