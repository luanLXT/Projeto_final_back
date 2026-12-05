namespace TaskFlow.Domain.Exceptions;

/// <summary>E-mail ou senha incorretos (vira HTTP 401).</summary>
public class InvalidCredentialsException() : DomainException("E-mail ou senha inválidos.");
