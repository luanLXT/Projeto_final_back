namespace TaskFlow.Application.DTOs.Auth;

/// <summary>Credenciais de acesso.</summary>
public record LoginRequest(string Email, string Senha);
