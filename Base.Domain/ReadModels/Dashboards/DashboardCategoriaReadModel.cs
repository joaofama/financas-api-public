namespace Base.Domain.ReadModels.Dashboards
{
    public class DashboardCategoriaReadModel
    {
        public Guid CategoriaPaiUuid { get; set; }
        public string CategoriaPaiNome { get; set; } = null!;

        public Guid CategoriaUuid { get; set; }
        public string CategoriaNome { get; set; } = null!;

        public decimal Valor { get; set; }
    }
}
