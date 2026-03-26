namespace Base.Application.Dashboards.Responses
{
    public class DashboardCategoriasMensalResponse
    {
        public List<DashboardCategoriaPrincipalResponse> Principal { get; set; } = [];
        public List<DashboardCategoriaDetalheResponse> Detalhes { get; set; } = [];
    }
}
