using AutoMapper;
using Base.Application.DespesasFixas.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.DespesasFixas.Queries.GetDespesaFixaByUuid
{
    public class GetDespesaFixaByUuidQueryHandler
      : IRequestHandler<
          GetDespesaFixaByUuidQuery,
          DespesaFixaResponse?>
    {
        private readonly IDespesaFixaReadRepository _repo;
        private readonly IMapper _mapper;

        public GetDespesaFixaByUuidQueryHandler(
            IDespesaFixaReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<DespesaFixaResponse?> Handle(
            GetDespesaFixaByUuidQuery query,
            CancellationToken ct)
        {
            var model = await _repo.GetByUuidAsync(
                query.UsuarioUuid,
                query.DespesaUuid);

            return model == null
                ? null
                : _mapper.Map<DespesaFixaResponse>(model);
        }
    }
}


