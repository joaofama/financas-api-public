using Base.Application.Dashboards.Responses;
using MediatR;

namespace Base.Application.Dashboards.Queries.GetDashboardComparativoAnual
{
    public class GetDashboardComparativoAnualQuery: IRequest<DashboardComparativoResponse>
    {
        public Guid UsuarioUuid { get; }
        public int Ano { get; }

        public GetDashboardComparativoAnualQuery(Guid usuarioUuid, int ano)
        {
            UsuarioUuid = usuarioUuid;
            Ano = ano;
        }
    }
}
