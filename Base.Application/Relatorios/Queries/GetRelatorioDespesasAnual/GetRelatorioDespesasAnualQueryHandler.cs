using Base.Application.Relatorios.Queries.GetRelatorioDespesasAnual;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Services;
using MediatR;

public class GetRelatorioDespesasAnualQueryHandler : IRequestHandler<GetRelatorioDespesasAnualQuery, GetRelatorioDespesasAnualResponse>
{
    private readonly IRelatorioReadRepository _repository;
    private readonly IRelatorioService _service;

    public GetRelatorioDespesasAnualQueryHandler(IRelatorioReadRepository repository, IRelatorioService service)
    {
        _repository = repository;
        _service = service;
    }

    public async Task<GetRelatorioDespesasAnualResponse> Handle(GetRelatorioDespesasAnualQuery request, CancellationToken ct)
    {
        // Busca os dados anuais filtrando por Ano e Usuário
        var dados = await _repository.ObterDespesasAnualPorCategoriaAsync(request.Ano, request.UsuarioUuid);

        var pdf = _service.GerarRelatorioDespesasAnualPdf(dados, request.Ano);

        return new GetRelatorioDespesasAnualResponse(pdf, $"relatorio_anual_{request.Ano}.pdf");
    }
}