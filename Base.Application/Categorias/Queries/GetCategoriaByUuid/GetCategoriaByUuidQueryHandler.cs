using AutoMapper;
using Base.Application.Categorias.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Categorias.Queries.GetCategoriaByUuid
{
    public class GetCategoriaByUuidQueryHandler
        : IRequestHandler<GetCategoriaByUuidQuery, CategoriaResponse?>
    {
        private readonly ICategoriaReadRepository _repo;
        private readonly IMapper _mapper;

        public GetCategoriaByUuidQueryHandler(
            ICategoriaReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<CategoriaResponse?> Handle(
            GetCategoriaByUuidQuery query,
            CancellationToken ct)
        {
            var categoria = await _repo.GetByUuidAsync(query.CategoriaUuid);
            return categoria == null
                ? null
                : _mapper.Map<CategoriaResponse>(categoria);
        }
    }
}
