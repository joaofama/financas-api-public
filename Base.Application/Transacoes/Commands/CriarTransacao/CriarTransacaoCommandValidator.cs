using FluentValidation;

namespace Base.Application.Transacoes.Commands.CriarTransacao
{
    public class CriarTransacaoCommandValidator
        : AbstractValidator<CriarTransacaoCommand>
    {
        public CriarTransacaoCommandValidator()
        {
            RuleFor(x => x.UsuarioUuid)
                .NotEmpty().WithMessage("Usuário é obrigatório.");

            RuleFor(x => x.CategoriaUuid)
                .NotEmpty().WithMessage("Categoria é obrigatória.");

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .WithMessage("Valor deve ser maior que zero.");

            RuleFor(x => x.Tipo)
                .NotEmpty()
                .Must(t => t == "E" || t == "S")
                .WithMessage("Tipo deve ser 'E' (Entrada) ou 'S' (Saída).");

            RuleFor(x => x.Descricao)
                .MaximumLength(255)
                .WithMessage("Descrição pode ter no máximo 255 caracteres.");
        }
    }
}
