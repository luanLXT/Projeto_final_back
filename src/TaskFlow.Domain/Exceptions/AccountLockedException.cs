namespace TaskFlow.Domain.Exceptions;

/// <summary>A conta está bloqueada por excesso de tentativas de login (RN04, vira HTTP 423).</summary>
public class AccountLockedException(DateTime bloqueadoAteUtc)
    : DomainException("Conta bloqueada por 15 minutos após 5 tentativas de login erradas. Tente novamente mais tarde.")
{
    public DateTime BloqueadoAteUtc { get; } = bloqueadoAteUtc;
}
