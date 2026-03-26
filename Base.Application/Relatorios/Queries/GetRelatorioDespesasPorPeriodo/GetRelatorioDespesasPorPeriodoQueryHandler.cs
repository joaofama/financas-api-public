using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Services;
using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioDespesasPorPeriodo;

public class GetRelatorioDespesasPorPeriodoQueryHandler : IRequestHandler<GetRelatorioDespesasPorPeriodoQuery, GetRelatorioDespesasCategoriaResponse>
{
    private readonly IRelatorioReadRepository _repository;
    private readonly IRelatorioService _service;

    public GetRelatorioDespesasPorPeriodoQueryHandler(IRelatorioReadRepository repository, IRelatorioService service)
    {
        _repository = repository;
        _service = service;
    }

    public async Task<GetRelatorioDespesasCategoriaResponse> Handle(
        GetRelatorioDespesasPorPeriodoQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Busca os dados filtrados pelo Usuário
        var dados = await _repository.ObterDespesasPorPeriodoAsync(request.Inicio, request.Fim, request.UsuarioUuid);

        // 2. Transforma em PDF
        var pdf = _service.GerarRelatorioDespesasPorPeriodoPdf(dados, request.Inicio, request.Fim);

        var nomeArquivo = $"relatorio_despesas_categoria_{request.Inicio:yyyyMM}.pdf";

        return new GetRelatorioDespesasCategoriaResponse(pdf, nomeArquivo);
    }
}