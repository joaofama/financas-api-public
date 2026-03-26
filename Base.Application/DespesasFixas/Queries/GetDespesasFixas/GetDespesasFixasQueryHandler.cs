using AutoMapper;
using Base.Application.Common.Pagination;
using Base.Application.DespesasFixas.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.DespesasFixas.Queries.GetDespesasFixas
{
    public class GetDespesasFixasQueryHandler
        : IRequestHandler<
            GetDespesasFixasQuery,
            PagedResponse<DespesaFixaResponse>>
    {
        private readonly IDespesaFixaReadRepository _repo;
        private readonly IMapper _mapper;

        public GetDespesasFixasQueryHandler(
            IDespesaFixaReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResponse<DespesaFixaResponse>> Handle(
            GetDespesasFixasQuery query,
            CancellationToken ct)
        {
            var paged = await _repo.GetByUsuarioAsync(
                query.UsuarioUuid,
                query.Pagination);

            return new PagedResponse<DespesaFixaResponse>
            {
                Items = _mapper.Map<IEnumerable<DespesaFixaResponse>>(paged.Items),
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalItems = paged.TotalItems,
                TotalPages = paged.TotalPages
            };
        }
    }

}
