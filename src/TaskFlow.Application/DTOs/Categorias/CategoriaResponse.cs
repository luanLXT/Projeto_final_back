namespace TaskFlow.Application.DTOs.Categorias;

/// <summary>Categoria com a quantidade de tarefas ligadas a ela.</summary>
public record CategoriaResponse(Guid Id, string Nome, int QuantidadeTarefas, DateTime CriadaEmUtc);
