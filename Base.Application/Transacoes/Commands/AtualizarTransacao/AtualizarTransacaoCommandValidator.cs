using FluentValidation;

namespace Base.Application.Transacoes.Commands.AtualizarTransacao
{
    public class AtualizarTransacaoCommandValidator
        : AbstractValidator<AtualizarTransacaoCommand>
    {
        public AtualizarTransacaoCommandValidator()
        {
            RuleFor(x => x.TransacaoUuid)
                .NotEmpty().WithMessage("Transação é obrigatória.");

            RuleFor(x => x.CategoriaUuid)
                .NotEmpty().WithMessage("Categoria é obrigatória.");

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .WithMessage("Valor deve ser maior que zero.");

            RuleFor(x => x.Descricao)
                .MaximumLength(255)
                .WithMessage("Descrição pode ter no máximo 255 caracteres.");
        }
    }
}
