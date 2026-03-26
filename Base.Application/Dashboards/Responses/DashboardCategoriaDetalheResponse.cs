namespace Base.Application.Dashboards.Responses
{
    public class DashboardCategoriaDetalheResponse
    {
        public string Id { get; set; } = null!;
        public string Name { get; set; } = null!;
        public List<DashboardCategoriaDetalheItemResponse> Data { get; set; } = [];
    }
}
