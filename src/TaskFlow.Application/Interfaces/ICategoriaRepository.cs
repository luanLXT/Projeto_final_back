using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

/// <summary>Acesso às categorias. Todas as consultas recebem o id do dono (RN06).</summary>
public interface ICategoriaRepository
{
    Task<Categoria?> ObterDoUsuarioAsync(Guid id, Guid usuarioId, CancellationToken ct = default);
}
