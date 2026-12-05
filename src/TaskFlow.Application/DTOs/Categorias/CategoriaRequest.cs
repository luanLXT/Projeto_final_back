namespace TaskFlow.Application.DTOs.Categorias;

/// <summary>Dados de uma categoria.</summary>
/// <param name="Nome">De 2 a 50 caracteres; único entre as categorias do usuário (RN15).</param>
public record CategoriaRequest(string Nome);
