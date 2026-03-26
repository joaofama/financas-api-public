using AutoMapper;
using Base.Application.Transacoes.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetTransacaoByUuid
{
    public class GetTransacaoByUuidQueryHandler
        : IRequestHandler<GetTransacaoByUuidQuery, TransacaoResponse?>
    {
        private readonly ITransacaoReadRepository _repo;
        private readonly IMapper _mapper;

        public GetTransacaoByUuidQueryHandler(
            ITransacaoReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<TransacaoResponse?> Handle(
            GetTransacaoByUuidQuery query,
            CancellationToken ct)
        {
            var readModel = await _repo.GetByUuidAsync(
                query.UsuarioUuid,
                query.TransacaoUuid
            );

            if (readModel == null)
                return null;

            return _mapper.Map<TransacaoResponse>(readModel);
        }
    }
}
