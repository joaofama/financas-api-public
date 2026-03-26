using AutoMapper;
using Base.Application.DespesasFixas.Responses;
using Base.Domain.ReadModels.DespesasFixas;

namespace Base.Application.DespesasFixas.Mappings
{
    public class DespesaFixaProfile : Profile
    {
        public DespesaFixaProfile()
        {
            CreateMap<DespesaFixaReadModel, DespesaFixaResponse>();
        }
    }
}
