using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Security;

/// <summary>
/// RN03: usa BCrypt, que embute um "sal" aleatório em cada hash e é lento de propósito,
/// o que dificulta ataques de força bruta.
/// </summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    private const int FatorDeTrabalho = 11;

    public string GerarHash(string senha) => BCrypt.Net.BCrypt.HashPassword(senha, FatorDeTrabalho);

    public bool Verificar(string senha, string hash) => BCrypt.Net.BCrypt.Verify(senha, hash);
}
