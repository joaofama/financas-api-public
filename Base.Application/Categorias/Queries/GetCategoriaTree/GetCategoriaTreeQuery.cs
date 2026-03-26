using Base.Application.Categorias.Responses;
using Base.Application.Common.Pagination;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriaTree
{
    public record GetCategoriaTreeQuery(
        Guid UsuarioUuid,
        string? Tipo,
        PaginationParams Pagination
    ) : IRequest<PagedResponse<CategoriaTreeResponse>>;

}
