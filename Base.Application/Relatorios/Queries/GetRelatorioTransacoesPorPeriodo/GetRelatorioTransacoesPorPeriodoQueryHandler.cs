using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Services;
using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioTransacoesPorPeriodo;

public class GetRelatorioTransacoesPorPeriodoQueryHandler
    : IRequestHandler<GetRelatorioTransacoesPorPeriodoQuery, GetRelatorioTransacoesResponse>
{
    private readonly IRelatorioReadRepository _readRepository;
    private readonly IRelatorioService _relatorioService;

    public GetRelatorioTransacoesPorPeriodoQueryHandler(
        IRelatorioReadRepository readRepository,
        IRelatorioService relatorioService)
    {
        _readRepository = readRepository;
        _relatorioService = relatorioService;
    }

    public async Task<GetRelatorioTransacoesResponse> Handle(GetRelatorioTransacoesPorPeriodoQuery request, CancellationToken ct)
    {
        // 1. Busca os dados filtrando também pelo UUID do usuário
        var dados = await _readRepository.ObterTransacoesPorPeriodoAsync(request.Inicio, request.Fim, request.UsuarioUuid);

        // 2. Transforma os dados em PDF
        var pdf = _relatorioService.GerarRelatorioTransacoesPorPeriodoPdf(dados, request.Inicio, request.Fim);

        return new GetRelatorioTransacoesResponse(
            pdf,
            $"relatorio_financeiro_{request.Inicio:yyyyMMdd}_a_{request.Fim:yyyyMMdd}.pdf"
        );
    }
}