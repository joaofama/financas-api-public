using Base.Application.Usuarios.Responses;
using Base.Application.Common.Pagination;
using Base.CrossCutting.Shared.Pagination;
using MediatR;


namespace Base.Application.Usuarios.Queries.GetAllUsuarios
{
    public record GetAllUsuariosQuery(PaginationParams Pagination) : IRequest<PagedResponse<UsuarioResponse>>;
}

