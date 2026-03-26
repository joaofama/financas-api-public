
using FluentValidation;

namespace Base.Application.Transacoes.Commands.ExcluirTransacao
{
    public class ExcluirTransacaoCommandValidator
        : AbstractValidator<ExcluirTransacaoCommand>
    {
        public ExcluirTransacaoCommandValidator()
        {
            RuleFor(x => x.TransacaoUuid)
                .NotEmpty().WithMessage("Transação é obrigatória.");
        }
    }
}
