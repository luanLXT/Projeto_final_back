using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.DTOs.Usuarios;

/// <summary>Dados públicos do usuário. Nunca inclui a senha nem o hash.</summary>
public record UsuarioResponse(Guid Id, string Nome, string Email, DateTime CriadoEmUtc)
{
    public static UsuarioResponse De(Usuario u) => new(u.Id, u.Nome, u.Email, u.CriadoEmUtc);
}
