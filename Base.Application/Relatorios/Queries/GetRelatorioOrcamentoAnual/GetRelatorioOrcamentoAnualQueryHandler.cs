using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Services;
using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioOrcamentoAnual;

public class GetRelatorioOrcamentoAnualQueryHandler
    : IRequestHandler<GetRelatorioOrcamentoAnualQuery, GetRelatorioOrcamentoAnualResponse>
{
    private readonly IRelatorioReadRepository _repository;
    private readonly IRelatorioService _service;

    public GetRelatorioOrcamentoAnualQueryHandler(
        IRelatorioReadRepository repository,
        IRelatorioService service)
    {
        _repository = repository;
        _service = service;
    }

    public async Task<GetRelatorioOrcamentoAnualResponse> Handle(
        GetRelatorioOrcamentoAnualQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Busca os dados comparativos (Estimado vs Realizado) no banco de dados.
        // O repositório já deve estar preparado para receber o UsuarioUuid.
        var dados = await _repository.ObterOrcamentoAnualComparativoAsync(
            request.Ano,
            request.UsuarioUuid);

        // 2. Chama o serviço de infraestrutura para gerar o binário do PDF.
        // O layout QuestPDF deve processar as linhas agrupadas por categoria.
        var pdf = _service.GerarRelatorioOrcamentoAnualPdf(dados, request.Ano);

        // 3. Define o nome amigável do arquivo para o download.
        var nomeArquivo = $"relatorio_orcamento_anual_{request.Ano}.pdf";

        return new GetRelatorioOrcamentoAnualResponse(pdf, nomeArquivo);
    }
}