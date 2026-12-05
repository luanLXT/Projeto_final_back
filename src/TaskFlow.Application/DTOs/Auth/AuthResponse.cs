using TaskFlow.Application.DTOs.Usuarios;

namespace TaskFlow.Application.DTOs.Auth;

/// <summary>Resultado do login: o token JWT a enviar no cabeçalho Authorization e quando ele expira.</summary>
public record AuthResponse(string Token, DateTime ExpiraEmUtc, UsuarioResponse Usuario);
