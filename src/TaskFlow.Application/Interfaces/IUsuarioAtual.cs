namespace TaskFlow.Application.Interfaces;

/// <summary>Identifica o usuário logado a partir do token da requisição.</summary>
public interface IUsuarioAtual
{
    Guid Id { get; }
}
