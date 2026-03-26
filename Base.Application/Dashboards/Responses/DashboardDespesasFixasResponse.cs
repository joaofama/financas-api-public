namespace Base.Application.Dashboards.Responses
{
    public class DashboardDespesasFixasResponse
    {
        public List<DashboardDespesaFixaItemResponse> Itens { get; set; } = [];
        public decimal Total { get; set; }
    }

    public class DashboardDespesaFixaItemResponse
    {
        public string Nome { get; set; } = null!;
        public string Icone { get; set; } = null!;
        public int DiaVencimento { get; set; }
        public decimal Valor { get; set; }
    }
}
