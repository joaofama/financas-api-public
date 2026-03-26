using MediatR;
using Base.Application.Orcamentos.Responses;

namespace Base.Application.Orcamentos.Queries.GetOrcamentosMensal
{
    public record GetOrcamentosMensalQuery(
        Guid UsuarioUuid,
        int Ano,
        int Mes
    ) : IRequest<List<OrcamentoListaResponse>>;
}
