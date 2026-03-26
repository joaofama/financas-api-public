using Base.Application.DespesasFixas.Responses;
using MediatR;

namespace Base.Application.DespesasFixas.Queries.GetDespesaFixaByUuid
{

    public record GetDespesaFixaByUuidQuery(
        Guid UsuarioUuid,
        Guid DespesaUuid
    ) : IRequest<DespesaFixaResponse?>;

}

