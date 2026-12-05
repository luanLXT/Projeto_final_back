using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tarefas;

/// <summary>Novos dados da tarefa. Tarefas concluídas precisam ser reabertas antes (RN13).</summary>
/// <param name="Titulo">Obrigatório, de 3 a 100 caracteres (RN07).</param>
/// <param name="Descricao">Opcional, até 500 caracteres (RN07).</param>
/// <param name="Prioridade">Baixa, Media ou Alta.</param>
/// <param name="DataVencimento">Opcional, no formato AAAA-MM-DD.</param>
/// <param name="CategoriaId">Opcional. Deve ser uma categoria do próprio usuário.</param>
public record AtualizarTarefaRequest(
    string Titulo,
    string? Descricao,
    Prioridade Prioridade,
    DateOnly? DataVencimento,
    Guid? CategoriaId);
