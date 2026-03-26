namespace Base.Api.Requests.Orcamentos
{
    public class CriarOrcamentoRequest
    {
        public Guid CategoriaUuid { get; set; }
        public int Ano { get; set; }
        public int Mes { get; set; }
        public string Tipo { get; set; } = null!;
        public decimal Valor { get; set; }
    }
}
