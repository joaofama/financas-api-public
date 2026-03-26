using Base.Application.Common.Pagination;
using Base.Application.Usuarios.Responses;
using Base.CrossCutting.Shared.Pagination;
using MediatR;

namespace Base.Application.Usuarios.Queries.GetUsuariosByNome
{
    public record GetUsuariosByNomeQuery(string? Nome, PaginationParams Pagination) : IRequest<PagedResponse<UsuarioResponse>>;
}
