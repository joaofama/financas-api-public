namespace Base.Application.Categorias.Responses
{
    public class CategoriaTreeGroupedResponse
    {
        public List<CategoriaTreeResponse> Despesas { get; set; } = new();
        public List<CategoriaTreeResponse> Receitas { get; set; } = new();
    }

}
