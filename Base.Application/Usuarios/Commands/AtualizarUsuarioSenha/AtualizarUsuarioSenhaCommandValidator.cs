using FluentValidation;

namespace Base.Application.Usuarios.Commands.AtualizarSenha
{
    public class AtualizarUsuarioSenhaCommandValidator : AbstractValidator<AtualizarUsuarioSenhaCommand>
    {     
        public AtualizarUsuarioSenhaCommandValidator()
        {

            RuleFor(x => x.SenhaAtual)
              .NotEmpty().WithMessage("Senha Atual é obrigatório.");

            RuleFor(x => x.NovaSenha)
                .NotEmpty().WithMessage("Nova Senha é obrigatório.");
           
        }
    }
}
