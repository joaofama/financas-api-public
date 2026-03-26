namespace Base.Api.Requests.Transacoes
{
    public class AtualizarTransacaoRequest
    {
        public Guid CategoriaUuid { get; set; }
        public decimal Valor { get; set; }
        public DateTime Data { get; set; }
        public string Tipo { get; set; } = null!;
        public string? Descricao { get; set; }
    }
}
