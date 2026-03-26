using Base.Application.DespesasFixas.Command.CriarDespesaFixa;
using FluentValidation;

namespace Base.Application.DespesasFixas.Commands.CriarDespesaFixa
{
    public class CriarDespesaFixaCommandValidator
        : AbstractValidator<CriarDespesaFixaCommand>
    {
        public CriarDespesaFixaCommandValidator()
        {
            RuleFor(x => x.CategoriaUuid)
                .NotEmpty();

            RuleFor(x => x.Valor)
                .GreaterThan(0);

            RuleFor(x => x.DiaVencimento)
                .InclusiveBetween(1, 31);

        }
    }
}
