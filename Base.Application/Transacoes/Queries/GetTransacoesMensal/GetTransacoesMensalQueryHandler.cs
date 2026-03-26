using AutoMapper;
using Base.Application.Transacoes.Queries.GetTransacoesMensal;
using Base.Application.Transacoes.Responses;
using Base.CrossCutting.Shared.Pagination;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Transacoes.Queries.GetTransacoesPorMesAno
{
    public class GetTransacoesMensalQueryHandler : IRequestHandler<GetTransacoesMensalQuery, PagedResult<TransacaoResponse>>
    {
        private readonly ITransacaoReadRepository _repo;
        private readonly IMapper _mapper;

        public GetTransacoesMensalQueryHandler(ITransacaoReadRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<PagedResult<TransacaoResponse>> Handle(GetTransacoesMensalQuery query, CancellationToken ct)
        {
            // 1. Calculamos o range no C#
            // Data Inicial: 01/01/2026 00:00:00
            var dataInicio = new DateTime(query.Ano, query.Mes, 1);

            // Data Final (limite): 01/02/2026 00:00:00 (Usaremos < DataFim no SQL)
            var dataFim = dataInicio.AddMonths(1);

            // Passamos essas datas para o repositório
            var result = await _repo.GetByMesAnoAsync(
                query.UsuarioUuid,
                dataInicio, 
                dataFim,   
                query.Busca,
                query.Pagination
            );

            return new PagedResult<TransacaoResponse>
            {
                Items = _mapper.Map<IEnumerable<TransacaoResponse>>(result.Items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems
            };
        }
    }
}
