using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.UsuarioSpecs;
using FluentValidation;

namespace Base.Application.Usuarios.Commands.AtualizarUsuario
{
    public class AtualizarUsuarioCommandValidator : AbstractValidator<AtualizarUsuarioCommand>
    {
        private readonly IUsuarioWriteRepository _repo;

        public AtualizarUsuarioCommandValidator(IUsuarioWriteRepository repo)
        {
            _repo = repo;

            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("Nome é obrigatório.")
                .MinimumLength(2).WithMessage("Nome muito curto.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email é obrigatório.")
                .EmailAddress().WithMessage("Email inválido.");

            RuleFor(x => x)
                .MustAsync(async (cmd, ct) =>
                {
                    var spec = new UsuarioEmailPertenceAOutroUsuarioSpec(cmd.UsuarioUuid, cmd.Email);
                    return !await _repo.ExistsAsync(spec);
                })
                .WithMessage("Já existe um usuário utilizando esse e-mail.");
        }
    }
}

