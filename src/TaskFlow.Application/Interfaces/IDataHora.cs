namespace TaskFlow.Application.Interfaces;

/// <summary>
/// Fonte de data e hora do sistema. Fica atrás de uma interface para que os testes
/// possam "congelar" o tempo e para calcular o "hoje" no fuso horário do usuário.
/// </summary>
public interface IDataHora
{
    DateTime AgoraUtc { get; }

    /// <summary>Data de hoje no fuso horário configurado (padrão: America/Sao_Paulo).</summary>
    DateOnly Hoje { get; }
}
