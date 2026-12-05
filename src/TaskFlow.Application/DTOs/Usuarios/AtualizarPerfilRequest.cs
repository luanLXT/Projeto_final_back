namespace TaskFlow.Application.DTOs.Usuarios;

/// <summary>Atualização do perfil. Para trocar a senha, informe a senha atual e a nova.</summary>
/// <param name="Nome">Nome de exibição (2 a 100 caracteres).</param>
/// <param name="Email">E-mail de login; não pode pertencer a outro usuário (RN01).</param>
/// <param name="SenhaAtual">Obrigatória somente quando NovaSenha for informada.</param>
/// <param name="NovaSenha">Opcional. Mínimo de 8 caracteres, com letra e número (RN02).</param>
public record AtualizarPerfilRequest(string Nome, string Email, string? SenhaAtual = null, string? NovaSenha = null);
