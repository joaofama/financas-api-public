using MediatR;
using Base.Application.Dashboards.Responses;

namespace Base.Application.Dashboards.Queries.GetDashboardCategoriasMensal
{
    public class GetDashboardCategoriasMensalQuery
        : IRequest<DashboardCategoriasMensalResponse>
    {
        public Guid UsuarioUuid { get; }
        public int Ano { get; }
        public int Mes { get; }

        public GetDashboardCategoriasMensalQuery(
            Guid usuarioUuid,
            int ano,
            int mes)
        {
            UsuarioUuid = usuarioUuid;
            Ano = ano;
            Mes = mes;
        }
    }
}
