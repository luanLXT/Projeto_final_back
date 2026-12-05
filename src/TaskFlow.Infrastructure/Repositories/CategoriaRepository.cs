using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class CategoriaRepository(TaskFlowDbContext db) : ICategoriaRepository
{
    public Task<Categoria?> ObterDoUsuarioAsync(Guid id, Guid usuarioId, CancellationToken ct = default) =>
        db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId, ct);
}
