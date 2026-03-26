namespace Base.Api.Requests.DespesasFixas
{
    public class AtualizarDespesaFixaRequest
    {
        public Guid CategoriaUuid { get; set; }
        public decimal Valor { get; set; }
        public int DiaVencimento { get; set; }
    }
}
