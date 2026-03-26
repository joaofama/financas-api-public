using Base.Domain.ReadModels.Relatorios;

namespace Base.Domain.Interfaces.Repositories.Read
{
    public interface IRelatorioReadRepository
    {
        Task<IEnumerable<RelatorioTransacaoReadModel>> ObterTransacoesPorPeriodoAsync(DateTime inicio, DateTime fim, Guid usuarioUuid);

        Task<IEnumerable<RelatorioDespesaCategoriaReadModel>> ObterDespesasPorPeriodoAsync(DateTime inicio, DateTime fim, Guid usuarioUuid);

        Task<IEnumerable<RelatorioDespesaAnualReadModel>> ObterDespesasAnualPorCategoriaAsync(int ano, Guid usuarioUuid);

        Task<(decimal SaldoInicial, IEnumerable<RelatorioEvolucaoFinanceiraReadModel> Dados)> ObterEvolucaoFinanceiraAsync(int ano, Guid usuarioUuid);

        Task<IEnumerable<RelatorioOrcamentoAnualReadModel>> ObterOrcamentoAnualComparativoAsync(int ano, Guid usuarioUuid);
    }
}




