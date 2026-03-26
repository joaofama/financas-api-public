using FluentValidation;

namespace Base.Application.Usuarios.Commands.RecuperarSenha;

public class RecuperarSenhaValidator : AbstractValidator<RecuperarSenhaCommand>
{
    public RecuperarSenhaValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório.")
            .EmailAddress().WithMessage("E-mail inválido.");
    }
}