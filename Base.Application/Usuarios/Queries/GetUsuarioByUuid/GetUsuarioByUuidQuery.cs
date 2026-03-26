using Base.Application.Usuarios.Responses;
using MediatR;

namespace Base.Application.Usuarios.Queries.GetUsuarioByUuid
{
    public record GetUsuarioByUuidQuery(Guid Uuid) : IRequest<UsuarioResponse?>;
}
