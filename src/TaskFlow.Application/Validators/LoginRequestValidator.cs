using FluentValidation;
using TaskFlow.Application.DTOs.Auth;

namespace TaskFlow.Application.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty().WithMessage("O e-mail é obrigatório.");
        RuleFor(r => r.Senha).NotEmpty().WithMessage("A senha é obrigatória.");
    }
}
