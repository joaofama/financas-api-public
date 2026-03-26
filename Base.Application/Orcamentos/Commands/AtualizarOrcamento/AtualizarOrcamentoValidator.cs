using Base.Application.Orcamentos.Commands.AtualizarOrcamento;
using FluentValidation;

namespace Base.Application.Orcamentos.Validators
{
    public class AtualizarOrcamentoValidator : AbstractValidator<AtualizarOrcamentoCommand>
    {
        public AtualizarOrcamentoValidator()
        {
            RuleFor(x => x.OrcamentoUuid)
                .NotEmpty()
                .WithMessage("Orçamento inválido.");

            RuleFor(x => x.CategoriaUuid)
                .NotEmpty()
                .WithMessage("Categoria é obrigatória.");

            RuleFor(x => x.Ano)
                .GreaterThan(2000)
                .WithMessage("Ano inválido.");

            RuleFor(x => x.Mes)
                .InclusiveBetween(1, 12)
                .WithMessage("Mês deve estar entre 1 e 12.");

            RuleFor(x => x.Tipo)
                .NotEmpty()
                .Must(x => x == "E" || x == "S")
                .WithMessage("Tipo deve ser 'E' (Entrada) ou 'S' (Saída).");

            RuleFor(x => x.Valor)
                .GreaterThan(0)
                .WithMessage("Valor deve ser maior que zero.");
        }
    }
}
