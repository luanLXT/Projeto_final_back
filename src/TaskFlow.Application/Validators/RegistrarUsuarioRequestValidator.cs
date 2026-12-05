using FluentValidation;
using TaskFlow.Application.DTOs.Auth;

namespace TaskFlow.Application.Validators;

public class RegistrarUsuarioRequestValidator : AbstractValidator<RegistrarUsuarioRequest>
{
    public RegistrarUsuarioRequestValidator()
    {
        RuleFor(r => r.Nome).NomeValido();
        RuleFor(r => r.Email).EmailValido();
        RuleFor(r => r.Senha).SenhaForte();
    }
}
