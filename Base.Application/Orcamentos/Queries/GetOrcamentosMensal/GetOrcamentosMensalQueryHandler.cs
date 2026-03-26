using Base.Application.Orcamentos.Responses;
using Base.Domain.Interfaces.Repositories.Read;
using MediatR;

namespace Base.Application.Orcamentos.Queries.GetOrcamentosMensal
{
    public class GetOrcamentosMensalQueryHandler
        : IRequestHandler<GetOrcamentosMensalQuery, List<OrcamentoListaResponse>>
    {
        private readonly IOrcamentoReadRepository _repository;

        public GetOrcamentosMensalQueryHandler(
            IOrcamentoReadRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<OrcamentoListaResponse>> Handle(
            GetOrcamentosMensalQuery request,
            CancellationToken cancellationToken)
        {
            var data = await _repository.GetMensalAsync(
                request.UsuarioUuid,
                request.Ano,
                request.Mes
            );

            return data.Select(o => new OrcamentoListaResponse
            {
                Uuid = o.Uuid,
                CategoriaUuid = o.CategoriaUuid,
                CategoriaNome = o.CategoriaNome,
                CategoriaIcone = o.CategoriaIcone,
                Tipo = o.Tipo,
                Valor = o.Valor
            }).ToList();
        }
    }
}
