using Base.Application.Transacoes.Responses;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetTransacaoByUuid
{
    public record GetTransacaoByUuidQuery(
        Guid UsuarioUuid,
        Guid TransacaoUuid
    ) : IRequest<TransacaoResponse?>;
}
