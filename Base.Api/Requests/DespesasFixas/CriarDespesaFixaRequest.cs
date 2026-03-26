namespace Base.Api.Requests.DespesasFixas
{
    public class CriarDespesaFixaRequest
    {
        public Guid CategoriaUuid { get; set; }
        public decimal Valor { get; set; }
        public int DiaVencimento { get; set; }        
    }
}


