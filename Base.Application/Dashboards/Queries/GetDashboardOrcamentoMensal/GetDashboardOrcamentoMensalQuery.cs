using Base.Application.Dashboards.Responses;
using MediatR;

namespace Base.Application.Dashboards.Queries.GetDashboardOrcamentoMensal
{
    public class GetDashboardOrcamentoMensalQuery
       : IRequest<DashboardOrcamentoMensalResponse>
    {
        public Guid UsuarioUuid { get; }
        public int Ano { get; }
        public int Mes { get; }

        public GetDashboardOrcamentoMensalQuery(Guid usuarioUuid, int ano, int mes)
        {
            UsuarioUuid = usuarioUuid;
            Ano = ano;
            Mes = mes;
        }
    }
}
