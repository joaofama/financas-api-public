using FluentValidation;

namespace Base.Application.DespesasFixas.Commands.AtualizarDespesaFixa
{
    public class AtualizarDespesaFixaCommandValidator
        : AbstractValidator<AtualizarDespesaFixaCommand>
    {
        public AtualizarDespesaFixaCommandValidator()
        {
            RuleFor(x => x.DespesaUuid)
                .NotEmpty();

            RuleFor(x => x.CategoriaUuid)
                .NotEmpty();

            RuleFor(x => x.Valor)
                .GreaterThan(0);

            RuleFor(x => x.DiaVencimento)
                .InclusiveBetween(1, 31);

        }
    }
}
