using AutoMapper;
using Base.Application.Usuarios.Responses;
using Base.Domain.ReadModels.Usuarios;

namespace Base.Application.Usuarios.Mappings
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<UsuarioReadModel, UsuarioResponse>();
        }
    }
}
