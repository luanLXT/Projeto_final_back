namespace TaskFlow.Domain.Exceptions;

/// <summary>Base de todas as exceções de negócio do TaskFlow.</summary>
public abstract class DomainException(string message) : Exception(message);
