using Microsoft.Extensions.Configuration;
using TaskFlow.Application.Interfaces;

namespace TaskFlow.Infrastructure.Services;

/// <summary>Data e hora reais, com o "hoje" calculado no fuso horário configurado.</summary>
public class DataHoraSistema(TimeProvider timeProvider, IConfiguration configuration) : IDataHora
{
    private readonly TimeZoneInfo _fuso = ObterFuso(configuration["App:FusoHorario"]);

    public DateTime AgoraUtc => timeProvider.GetUtcNow().UtcDateTime;

    public DateOnly Hoje => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(AgoraUtc, _fuso));

    private static TimeZoneInfo ObterFuso(string? id)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id ?? "America/Sao_Paulo");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.CreateCustomTimeZone("BRT", TimeSpan.FromHours(-3), "Brasília", "Brasília");
        }
    }
}
