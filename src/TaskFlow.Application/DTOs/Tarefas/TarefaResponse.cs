using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tarefas;

/// <summary>Tarefa devolvida pela API. "Atrasada" é calculada, não é um status (RN12).</summary>
public record TarefaResponse(
    Guid Id,
    string Titulo,
    string? Descricao,
    StatusTarefa Status,
    Prioridade Prioridade,
    DateOnly? DataVencimento,
    bool Atrasada,
    Guid? CategoriaId,
    string? CategoriaNome,
    DateTime CriadaEmUtc,
    DateTime AtualizadaEmUtc,
    DateTime? ConcluidaEmUtc)
{
    public static TarefaResponse De(Tarefa t, DateOnly hoje) => new(
        t.Id, t.Titulo, t.Descricao, t.Status, t.Prioridade, t.DataVencimento,
        t.IsAtrasada(hoje), t.CategoriaId, t.Categoria?.Nome,
        t.CriadaEmUtc, t.AtualizadaEmUtc, t.ConcluidaEmUtc);
}
