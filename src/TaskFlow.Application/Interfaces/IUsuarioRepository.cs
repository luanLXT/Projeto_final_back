using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken ct = default);
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default);

    /// <summary>RN01: verifica se o e-mail já pertence a outro usuário.</summary>
    Task<bool> EmailEmUsoAsync(string email, Guid? ignorarUsuarioId = null, CancellationToken ct = default);

    Task AdicionarAsync(Usuario usuario, CancellationToken ct = default);
}
