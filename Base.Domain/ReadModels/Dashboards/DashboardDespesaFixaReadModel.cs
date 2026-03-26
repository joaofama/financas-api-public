namespace Base.Domain.ReadModels.Dashboards
{
    public class DashboardDespesaFixaReadModel
    {
        public string Nome { get; set; } = null!;
        public string Icone { get; set; } = null!;
        public int DiaVencimento { get; set; }
        public decimal Valor { get; set; }
    }
}
