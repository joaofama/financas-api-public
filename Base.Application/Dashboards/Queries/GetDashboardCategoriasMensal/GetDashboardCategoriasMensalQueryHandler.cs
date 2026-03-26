using Base.Application.Dashboards.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Dashboards.Queries.GetDashboardCategoriasMensal
{
    public class GetDashboardCategoriasMensalQueryHandler : IRequestHandler<GetDashboardCategoriasMensalQuery, DashboardCategoriasMensalResponse>
    {
        private readonly IDashboardReadRepository _repository;

        public GetDashboardCategoriasMensalQueryHandler(
            IDashboardReadRepository repository)
        {
            _repository = repository;
        }

        public async Task<DashboardCategoriasMensalResponse> Handle(
            GetDashboardCategoriasMensalQuery request,
            CancellationToken cancellationToken)
        {
            var dados = await _repository.GetCategoriasMensalAsync(
                request.UsuarioUuid,
                request.Ano,
                request.Mes
            );

            var agrupado = dados
                .GroupBy(x => new
                {
                    x.CategoriaPaiUuid,
                    x.CategoriaPaiNome
                });

            var principais = new List<DashboardCategoriaPrincipalResponse>();
            var detalhes = new List<DashboardCategoriaDetalheResponse>();

            foreach (var grupo in agrupado)
            {
                var totalPai = grupo.Sum(x => x.Valor);
                var id = grupo.Key.CategoriaPaiUuid.ToString();

                // CARD PRINCIPAL
                principais.Add(new DashboardCategoriaPrincipalResponse
                {
                    Name = grupo.Key.CategoriaPaiNome,
                    Y = totalPai,
                    Drilldown = id
                });

                // DRILLDOWN
                detalhes.Add(new DashboardCategoriaDetalheResponse
                {
                    Id = id,
                    Name = $"Detalhes: {grupo.Key.CategoriaPaiNome}",
                    Data = grupo.Select(x => new DashboardCategoriaDetalheItemResponse
                    {
                        Name = x.CategoriaNome,
                        Y = x.Valor
                    }).ToList()
                });
            }

            return new DashboardCategoriasMensalResponse
            {
                Principal = principais,
                Detalhes = detalhes
            };
        }
    }
}
