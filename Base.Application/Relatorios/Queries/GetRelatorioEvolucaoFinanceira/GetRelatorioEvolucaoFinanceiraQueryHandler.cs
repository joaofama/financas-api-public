using Base.Application.Relatorios.Queries.GetRelatorioEvolucaoFinanceira;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Services;
using MediatR;

namespace Base.Application.Relatorios.Queries.GetRelatorioEvolucao;

public class GetRelatorioEvolucaoFinanceiraQueryHandler
    : IRequestHandler<GetRelatorioEvolucaoFinanceiraQuery, GetRelatorioEvolucaoFinanceiraResponse>
{
    private readonly IRelatorioReadRepository _repository;
    private readonly IRelatorioService _service;

    public GetRelatorioEvolucaoFinanceiraQueryHandler(
        IRelatorioReadRepository repository,
        IRelatorioService service)
    {
        _repository = repository;
        _service = service;
    }

    public async Task<GetRelatorioEvolucaoFinanceiraResponse> Handle(
        GetRelatorioEvolucaoFinanceiraQuery request,
        CancellationToken cancellationToken)
    {
        // 1. O Repositório agora retorna uma Tupla contendo:
        //    - SaldoInicial: Soma de tudo (Entradas - Saídas + Saldo Cadastro) antes do ano solicitado.
        //    - Dados: Lista mensal de Receitas e Despesas do ano atual.
        var (saldoInicial, dados) = await _repository.ObterEvolucaoFinanceiraAsync(
            request.Ano,
            request.UsuarioUuid);

        // 2. O Serviço recebe o saldo inicial para que a primeira linha do PDF 
        //    já comece com o valor acumulado real do usuário.
        var pdf = _service.GerarRelatorioEvolucaoFinanceiraPdf(
            dados,
            request.Ano,
            saldoInicial);

        // 3. Montagem do nome do arquivo
        var nomeArquivo = $"evolucao_financeira_{request.Ano}.pdf";

        return new GetRelatorioEvolucaoFinanceiraResponse(pdf, nomeArquivo);
    }
}