using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tarefas;

public enum OrdenarTarefasPor
{
    Vencimento,
    Prioridade,
    Criacao
}

public enum DirecaoOrdenacao
{
    Asc,
    Desc
}

/// <summary>Filtros e ordenação da lista de tarefas (RB07). Todos são opcionais.</summary>
public class TarefaFiltro
{
    /// <summary>Somente tarefas com este status.</summary>
    public StatusTarefa? Status { get; init; }

    /// <summary>Somente tarefas com esta prioridade.</summary>
    public Prioridade? Prioridade { get; init; }

    /// <summary>Somente tarefas desta categoria.</summary>
    public Guid? CategoriaId { get; init; }

    /// <summary>true: só as atrasadas; false: só as que não estão atrasadas (RN12).</summary>
    public bool? Atrasadas { get; init; }

    /// <summary>Campo de ordenação. Padrão: Vencimento (tarefas sem prazo ficam no fim).</summary>
    public OrdenarTarefasPor OrdenarPor { get; init; } = OrdenarTarefasPor.Vencimento;

    /// <summary>Asc (crescente) ou Desc (decrescente). Padrão: Asc.</summary>
    public DirecaoOrdenacao Direcao { get; init; } = DirecaoOrdenacao.Asc;
}
