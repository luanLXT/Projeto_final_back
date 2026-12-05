using TaskFlow.Application.Interfaces;

namespace TaskFlow.Tests.Fakes;

/// <summary>Relógio "congelado" para os testes não dependerem da hora real.</summary>
public class DataHoraFixa : IDataHora
{
    public static readonly DateTime Padrao = new(2026, 12, 4, 15, 0, 0, DateTimeKind.Utc);

    public DateTime AgoraUtc { get; set; } = Padrao;
    public DateOnly Hoje => DateOnly.FromDateTime(AgoraUtc);

    public void Avancar(TimeSpan tempo) => AgoraUtc = AgoraUtc.Add(tempo);
}
