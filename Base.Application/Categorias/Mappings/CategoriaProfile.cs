using AutoMapper;
using Base.Application.Categorias.Responses;
using Base.Domain.ReadModels.Categorias;

namespace Base.Application.Categorias.Mappings
{
    public class CategoriaProfile : Profile
    {
        public CategoriaProfile()
        {
            CreateMap<CategoriaReadModel, CategoriaResponse>();
        }
    }
}
