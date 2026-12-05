using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tarefas;

/// <summary>Novo status. Ordem: Pendente → EmAndamento → Concluida; Concluida pode voltar a Pendente (RN10).</summary>
public record AlterarStatusRequest(StatusTarefa Status);
