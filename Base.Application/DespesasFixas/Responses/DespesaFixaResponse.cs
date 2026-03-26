namespace Base.Application.DespesasFixas.Responses
{
    public class DespesaFixaResponse
    {
        public Guid Uuid { get; set; }

        public Guid CategoriaUuid { get; set; }
        public string CategoriaNome { get; set; } = null!;

        public string CategoriaIcone { get; set; } = null!;

        public string? CategoriaPaiNome { get; set; }

        public string? CategoriaPaiIcone { get; set; }

        public decimal Valor { get; set; }
        public int DiaVencimento { get; set; }

        public string? Descricao { get; set; }

        public DateTime DataCriacao { get; set; }
    }
}


