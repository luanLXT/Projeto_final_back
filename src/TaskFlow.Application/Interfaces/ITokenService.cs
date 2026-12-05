using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public record TokenGerado(string Token, DateTime ExpiraEmUtc);

/// <summary>Gera o token JWT que prova que o usuário fez login (RN05: expira em 1 hora).</summary>
public interface ITokenService
{
    TokenGerado Gerar(Usuario usuario);
}
