using Base.Application.Common.Pagination;
using Base.Application.DespesasFixas.Responses;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.DespesasFixas.Queries.GetDespesasFixas
{
    public record GetDespesasFixasQuery(
        Guid UsuarioUuid,
        PaginationParams Pagination
    ) : IRequest<PagedResponse<DespesaFixaResponse>>;
}
