namespace Base.Application.Dashboards.Responses
{
    public class DashboardOrcamentoMensalResponse
    {
        public DashboardOrcamentoResumoResponse Resumo { get; set; } = null!;
        public List<DashboardOrcamentoCategoriaResponse> Categorias { get; set; } = [];
        public List<string> Insights { get; set; } = [];
    }
}
