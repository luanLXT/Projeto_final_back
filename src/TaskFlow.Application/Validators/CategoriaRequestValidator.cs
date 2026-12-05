using FluentValidation;
using TaskFlow.Application.DTOs.Categorias;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Validators;

public class CategoriaRequestValidator : AbstractValidator<CategoriaRequest>
{
    public CategoriaRequestValidator()
    {
        RuleFor(r => r.Nome)
            .Must(n => !string.IsNullOrWhiteSpace(n)).WithMessage("O nome da categoria é obrigatório.")
            .Must(n => n is null || n.Trim().Length is >= 2 and <= Categoria.NomeTamanhoMaximo)
            .WithMessage($"O nome da categoria deve ter entre 2 e {Categoria.NomeTamanhoMaximo} caracteres.");
    }
}
