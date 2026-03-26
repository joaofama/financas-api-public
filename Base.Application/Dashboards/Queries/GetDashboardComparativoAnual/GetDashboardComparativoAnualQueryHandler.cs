using Base.Application.Dashboards.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;
using System.Globalization;

namespace Base.Application.Dashboards.Queries.GetDashboardComparativoAnual
{
    public class GetDashboardComparativoAnualQueryHandler
        : IRequestHandler<GetDashboardComparativoAnualQuery, DashboardComparativoResponse>
    {
        private readonly IDashboardReadRepository _repo;
        private readonly CultureInfo _ptBr = new CultureInfo("pt-BR");

        public GetDashboardComparativoAnualQueryHandler(IDashboardReadRepository repo)
        {
            _repo = repo;
        }

        public async Task<DashboardComparativoResponse> Handle(
            GetDashboardComparativoAnualQuery request,
            CancellationToken cancellationToken)
        {
            var dados = await _repo.GetComparativoAnualAsync(
                request.UsuarioUuid,
                request.Ano
            );

            var response = new DashboardComparativoResponse();

            for (int mes = 1; mes <= 12; mes++)
            {
                var item = dados.FirstOrDefault(x => x.Mes == mes);

                var mesAbreviado = _ptBr.DateTimeFormat.GetAbbreviatedMonthName(mes);                
                mesAbreviado = char.ToUpper(mesAbreviado[0]) + mesAbreviado.Substring(1);

                response.Labels.Add(mesAbreviado);
                response.Receitas.Add(item?.TotalReceitas ?? 0);
                response.Despesas.Add(item?.TotalDespesas ?? 0);
            }

            return response;
        }
    }
}
