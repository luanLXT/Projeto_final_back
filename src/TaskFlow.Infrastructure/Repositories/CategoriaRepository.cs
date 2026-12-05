using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Persistence;

namespace TaskFlow.Infrastructure.Repositories;

public class CategoriaRepository(TaskFlowDbContext db) : ICategoriaRepository
{
    public Task<Categoria?> ObterDoUsuarioAsync(Guid id, Guid usuarioId, CancellationToken ct = default) =>
        db.Categorias.FirstOrDefaultAsync(c => c.Id == id && c.UsuarioId == usuarioId, ct);

    public async Task<IReadOnlyList<CategoriaResponse>> ListarDoUsuarioAsync(Guid usuarioId, CancellationToken ct = default) =>
        await db.Categorias
            .AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId)
            .OrderBy(c => c.Nome)
            .Select(c => new CategoriaResponse(c.Id, c.Nome, c.Tarefas.Count, c.CriadaEmUtc))
            .ToListAsync(ct);

    public Task<bool> NomeEmUsoAsync(Guid usuarioId, string nome, Guid? ignorarCategoriaId = null, CancellationToken ct = default)
    {
        var nomeMinusculo = nome.ToLower();
        return db.Categorias.AnyAsync(c =>
            c.UsuarioId == usuarioId
            && c.Nome.ToLower() == nomeMinusculo
            && c.Id != ignorarCategoriaId, ct);
    }

    public Task<int> ContarTarefasAsync(Guid categoriaId, CancellationToken ct = default) =>
        db.Tarefas.CountAsync(t => t.CategoriaId == categoriaId, ct);

    public async Task AdicionarAsync(Categoria categoria, CancellationToken ct = default) =>
        await db.Categorias.AddAsync(categoria, ct);

    public void Remover(Categoria categoria) => db.Categorias.Remove(categoria);
}
