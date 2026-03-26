namespace Base.Domain.ReadModels.Transacoes
{
    public class ResumoMensalReadModel
    {
        public decimal SaldoInicial { get; set; }
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
    }
}
