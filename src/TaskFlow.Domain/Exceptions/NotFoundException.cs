namespace TaskFlow.Domain.Exceptions;

/// <summary>O recurso não existe ou pertence a outro usuário (vira HTTP 404).</summary>
public class NotFoundException(string message) : DomainException(message);
