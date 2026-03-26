using Base.Application.Common.Pagination;
using Base.Application.Transacoes.Responses;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetTransacoesPorPeriodo
{
    public record GetTransacoesPorPeriodoQuery(
        Guid UsuarioUuid,
        DateTime? Inicio,
        DateTime? Fim,
        string? Tipo,
        PaginationParams Pagination
    ) : IRequest<PagedResponse<TransacaoResponse>>;


}

