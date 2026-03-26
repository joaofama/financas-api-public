using FluentValidation;

namespace Base.Application.Transacoes.Queries.GetTransacoesPorPeriodo
{
    public class GetTransacoesPorPeriodoQueryValidator
        : AbstractValidator<GetTransacoesPorPeriodoQuery>
    {
        public GetTransacoesPorPeriodoQueryValidator()
        {
            RuleFor(x => x.Pagination.Page)
                .GreaterThan(0);

            RuleFor(x => x.Pagination.PageSize)
                .InclusiveBetween(1, 100);
        }
    }

}
