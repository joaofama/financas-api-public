using Base.Domain.ReadModels.Dashboards;

namespace Base.Domain.Interfaces.Repositories.Read
{
    public interface IDashboardReadRepository
    {
        // Categorias (gráfico com drilldown)
        Task<IEnumerable<DashboardCategoriaReadModel>> GetCategoriasMensalAsync(Guid usuarioUuid, int ano, int mes);

        // Comparativo Receita x Despesa (linha)
        Task<IEnumerable<DashboardComparativoReadModel>> GetComparativoAnualAsync(Guid usuarioUuid, int ano);

        // Despesas fixas (lado direito)
        Task<IEnumerable<DashboardDespesaFixaReadModel>> GetDespesasFixasAsync(Guid usuarioUuid);
    }
}
