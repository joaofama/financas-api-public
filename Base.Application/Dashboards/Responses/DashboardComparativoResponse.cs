namespace Base.Application.Dashboards.Responses
{
    public class DashboardComparativoResponse
    {
        public List<string> Labels { get; set; } = [];
        public List<decimal> Receitas { get; set; } = [];
        public List<decimal> Despesas { get; set; } = [];
    }
}
