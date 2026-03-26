using Base.Application.Dashboards.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Dashboards.Queries.GetDashboardDespesasFixas
{
    public class GetDashboardDespesasFixasQueryHandler
        : IRequestHandler<GetDashboardDespesasFixasQuery, DashboardDespesasFixasResponse>
    {
        private readonly IDashboardReadRepository _repo;

        public GetDashboardDespesasFixasQueryHandler(IDashboardReadRepository repo)
        {
            _repo = repo;
        }

        public async Task<DashboardDespesasFixasResponse> Handle(
            GetDashboardDespesasFixasQuery request,
            CancellationToken cancellationToken)
        {
            var itens = await _repo.GetDespesasFixasAsync(request.UsuarioUuid);

            return new DashboardDespesasFixasResponse
            {
                Itens = itens.Select(x => new DashboardDespesaFixaItemResponse
                {
                    Nome = x.Nome,
                    Valor = x.Valor,
                    Icone = x.Icone,
                    DiaVencimento = x.DiaVencimento,
                }).ToList(),

                Total = itens.Sum(x => x.Valor)
            };
        }
    }
}

