using AutoMapper;
using Base.Application.Common.Pagination;
using Base.Application.Transacoes.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetTransacoesPorPeriodo
{
    public class GetTransacoesPorPeriodoQueryHandler
        : IRequestHandler<
            GetTransacoesPorPeriodoQuery,
            PagedResponse<TransacaoResponse>>
    {
        private readonly ITransacaoReadRepository _repo;
        private readonly IMapper _mapper;

        public GetTransacoesPorPeriodoQueryHandler(
            ITransacaoReadRepository repo,
            IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResponse<TransacaoResponse>> Handle(
            GetTransacoesPorPeriodoQuery query,
            CancellationToken ct)
        {
            var pagedResult = await _repo.GetByPeriodoAsync(
                query.UsuarioUuid,
                query.Inicio,
                query.Fim,
                query.Tipo,
                query.Pagination
            );

            var responseItems = _mapper.Map<IEnumerable<TransacaoResponse>>(
                pagedResult.Items);

            return new PagedResponse<TransacaoResponse>
            {
                Items = responseItems,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize,
                TotalItems = pagedResult.TotalItems,
                TotalPages = pagedResult.TotalPages
            };
        }
    }
}
