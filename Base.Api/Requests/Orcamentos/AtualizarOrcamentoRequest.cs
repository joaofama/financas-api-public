namespace Base.Api.Requests.Orcamentos
{
    public class AtualizarOrcamentoRequest
    {
        public Guid CategoriaUuid { get; set; }

        public int Ano { get; set; }

        public int Mes { get; set; }

        /// <summary>
        /// E = Receita | S = Despesa
        /// </summary>
        public string Tipo { get; set; } = null!;

        public decimal Valor { get; set; }
    }
}
