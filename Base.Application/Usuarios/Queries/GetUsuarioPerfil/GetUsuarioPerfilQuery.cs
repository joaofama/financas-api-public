using Base.Application.Usuarios.Responses;
using MediatR;

namespace Base.Application.Usuarios.Queries.GetUsuarioPerfil
{
    public class GetUsuarioPerfilQuery : IRequest<UsuarioPerfilResponse>
    {
        public Guid UsuarioUuid { get; }
        public string BaseUrl { get; }

        public GetUsuarioPerfilQuery(Guid usuarioUuid, string baseUrl)
        {
            UsuarioUuid = usuarioUuid;
            BaseUrl = baseUrl;
        }
    }
}
