using FluentValidation;
using TaskFlow.Application.DTOs.Usuarios;

namespace TaskFlow.Application.Validators;

public class AtualizarPerfilRequestValidator : AbstractValidator<AtualizarPerfilRequest>
{
    public AtualizarPerfilRequestValidator()
    {
        RuleFor(r => r.Nome).NomeValido();
        RuleFor(r => r.Email).EmailValido();

        When(r => !string.IsNullOrEmpty(r.NovaSenha), () =>
        {
            RuleFor(r => r.NovaSenha).SenhaForte();
            RuleFor(r => r.SenhaAtual).NotEmpty().WithMessage("Informe a senha atual para definir uma nova senha.");
        });
    }
}
