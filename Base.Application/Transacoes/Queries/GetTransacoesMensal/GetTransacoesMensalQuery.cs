using Base.Application.Transacoes.Responses;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetTransacoesMensal
{
    public record GetTransacoesMensalQuery(
        Guid UsuarioUuid,
        int Ano,
        int Mes,
        string? Busca,
        PaginationParams Pagination
    ) : IRequest<PagedResult<TransacaoResponse>>;
}
