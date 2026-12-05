namespace TaskFlow.Application.DTOs.Auth;

/// <summary>Dados para criar uma conta.</summary>
/// <param name="Nome">Nome de exibição (2 a 100 caracteres).</param>
/// <param name="Email">E-mail único no sistema (RN01).</param>
/// <param name="Senha">Mínimo de 8 caracteres, com pelo menos uma letra e um número (RN02).</param>
public record RegistrarUsuarioRequest(string Nome, string Email, string Senha);
