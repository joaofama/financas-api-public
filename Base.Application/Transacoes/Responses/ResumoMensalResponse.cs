namespace Base.Application.Transacoes.Responses
{
    public class ResumoMensalResponse
    {
        public decimal SaldoInicial { get; set; }
        public decimal Receitas { get; set; }
        public decimal Despesas { get; set; }
        public decimal SaldoFinal => SaldoInicial + Receitas - Despesas;
    }
}
