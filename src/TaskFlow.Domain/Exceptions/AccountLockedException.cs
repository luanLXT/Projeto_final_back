namespace TaskFlow.Domain.Exceptions;

/// <summary>A conta está bloqueada por excesso de tentativas de login (RN04, vira HTTP 423).</summary>
public class AccountLockedException(DateTime bloqueadoAteUtc)
    : DomainException($"Conta bloqueada por excesso de tentativas. Tente novamente após {bloqueadoAteUtc:HH:mm} (UTC).")
{
    public DateTime BloqueadoAteUtc { get; } = bloqueadoAteUtc;
}
