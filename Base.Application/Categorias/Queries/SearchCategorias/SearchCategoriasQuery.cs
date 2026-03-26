using Base.Application.Common.Pagination;
using Base.Application.Categorias.Responses;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.Categorias.Queries.SearchCategorias
{
    public record SearchCategoriasQuery(
        Guid UsuarioUuid,
        string? Nome,
        PaginationParams Pagination
    ) : IRequest<PagedResponse<CategoriaResponse>>;

}
