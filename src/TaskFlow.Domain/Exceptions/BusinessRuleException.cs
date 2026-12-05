namespace TaskFlow.Domain.Exceptions;

/// <summary>Uma regra de negócio foi violada (vira HTTP 400).</summary>
public class BusinessRuleException(string message) : DomainException(message);
