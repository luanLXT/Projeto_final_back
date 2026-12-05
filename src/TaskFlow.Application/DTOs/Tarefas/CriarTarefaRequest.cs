using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs.Tarefas;

/// <summary>Dados para criar uma tarefa.</summary>
/// <param name="Titulo">Obrigatório, de 3 a 100 caracteres (RN07).</param>
/// <param name="Descricao">Opcional, até 500 caracteres (RN07).</param>
/// <param name="Prioridade">Baixa, Media ou Alta. Se omitida, a tarefa nasce com prioridade Media (RN08).</param>
/// <param name="DataVencimento">Opcional, no formato AAAA-MM-DD. Não pode ser anterior a hoje (RN09).</param>
/// <param name="CategoriaId">Opcional. Deve ser uma categoria do próprio usuário.</param>
public record CriarTarefaRequest(
    string Titulo,
    string? Descricao = null,
    Prioridade? Prioridade = null,
    DateOnly? DataVencimento = null,
    Guid? CategoriaId = null);
