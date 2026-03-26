namespace Base.Application.Orcamentos.Responses
{
    public class OrcamentoListaResponse
    {
        public Guid Uuid { get; set; }
        public Guid CategoriaUuid { get; set; }
        public string CategoriaNome { get; set; } = null!;
        public string? CategoriaIcone { get; set; }
        public string Tipo { get; set; } = null!;
        public decimal Valor { get; set; }
    }
}
