namespace TaskFlow.Application.Interfaces;

/// <summary>Gera e confere o hash das senhas (RN03).</summary>
public interface IPasswordHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string hash);
}
