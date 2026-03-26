using Base.Application.Common.Pagination;
using Base.Application.Categorias.Responses;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriasByUsuario
{
    public record GetCategoriasByUsuarioQuery(Guid UsuarioUuid, PaginationParams Pagination) : IRequest<PagedResponse<CategoriaResponse>>;
}