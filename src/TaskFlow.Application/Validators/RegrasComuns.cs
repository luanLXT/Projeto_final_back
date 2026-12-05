using FluentValidation;

namespace TaskFlow.Application.Validators;

/// <summary>Regras de validação reutilizadas por mais de um validador.</summary>
public static class RegrasComuns
{
    public static IRuleBuilderOptions<T, string> NomeValido<T>(this IRuleBuilder<T, string> regra) =>
        regra.NotEmpty().WithMessage("O nome é obrigatório.")
             .Length(2, 100).WithMessage("O nome deve ter entre 2 e 100 caracteres.");

    public static IRuleBuilderOptions<T, string> EmailValido<T>(this IRuleBuilder<T, string> regra) =>
        regra.NotEmpty().WithMessage("O e-mail é obrigatório.")
             .EmailAddress().WithMessage("Informe um e-mail válido.")
             .MaximumLength(150).WithMessage("O e-mail deve ter no máximo 150 caracteres.");

    /// <summary>RN02: mínimo de 8 caracteres, com pelo menos uma letra e um número.</summary>
    public static IRuleBuilderOptions<T, string?> SenhaForte<T>(this IRuleBuilder<T, string?> regra) =>
        regra.NotEmpty().WithMessage("A senha é obrigatória.")
             .MinimumLength(8).WithMessage("A senha deve ter no mínimo 8 caracteres.")
             .MaximumLength(72).WithMessage("A senha deve ter no máximo 72 caracteres.")
             .Matches("[A-Za-z]").WithMessage("A senha deve conter pelo menos uma letra.")
             .Matches("[0-9]").WithMessage("A senha deve conter pelo menos um número.");
}
