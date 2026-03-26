using MediatR;
using Base.Application.Dashboards.Responses;

namespace Base.Application.Dashboards.Queries.GetDashboardDespesasFixas
{
    public class GetDashboardDespesasFixasQuery
        : IRequest<DashboardDespesasFixasResponse>
    {
        public Guid UsuarioUuid { get; }

        public GetDashboardDespesasFixasQuery(Guid usuarioUuid)
        {
            UsuarioUuid = usuarioUuid;
        }
    }
}
