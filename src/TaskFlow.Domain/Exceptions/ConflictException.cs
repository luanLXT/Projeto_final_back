namespace TaskFlow.Domain.Exceptions;

/// <summary>A operação conflita com dados existentes, como e-mail duplicado (vira HTTP 409).</summary>
public class ConflictException(string message) : DomainException(message);
