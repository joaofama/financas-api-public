using Base.Domain.ReadModels.Relatorios;

namespace Base.Domain.Interfaces.Services;

public interface IRelatorioService
{
    byte[] GerarRelatorioTransacoesPorPeriodoPdf(IEnumerable<RelatorioTransacaoReadModel> dados, DateTime inicio, DateTime fim);

    byte[] GerarRelatorioDespesasPorPeriodoPdf(IEnumerable<RelatorioDespesaCategoriaReadModel> dados, DateTime inicio, DateTime fim);

    byte[] GerarRelatorioDespesasAnualPdf(IEnumerable<RelatorioDespesaAnualReadModel> dados, int ano);

    byte[] GerarRelatorioEvolucaoFinanceiraPdf(IEnumerable<RelatorioEvolucaoFinanceiraReadModel> dados, int ano, decimal saldoInicial);

    byte[] GerarRelatorioOrcamentoAnualPdf(IEnumerable<RelatorioOrcamentoAnualReadModel> dados, int ano);
}


