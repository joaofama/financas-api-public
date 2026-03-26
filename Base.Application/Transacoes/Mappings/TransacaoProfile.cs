using AutoMapper;
using Base.Application.Transacoes.Responses;
using Base.Domain.ReadModels.Transacoes;

namespace Base.Application.Transacoes.Mappings
{
    public class TransacaoProfile : Profile
    {
        public TransacaoProfile()
        {
            CreateMap<TransacaoReadModel, TransacaoResponse>();         
        }
    }
}
