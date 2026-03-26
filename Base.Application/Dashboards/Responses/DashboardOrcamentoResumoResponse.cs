namespace Base.Application.Dashboards.Responses
{
    public class DashboardOrcamentoResumoResponse
    {
        public decimal ReceitasReal { get; set; }
        public decimal ReceitasPrevisto { get; set; }
        public decimal ReceitasRestante { get; set; }
        public decimal ReceitasPercentual { get; set; }

        public decimal GastosReal { get; set; }
        public decimal GastosPrevisto { get; set; }
        public decimal GastosRestante { get; set; }
        public decimal GastosPercentual { get; set; }

        public decimal SaldoReal { get; set; }
        public decimal SaldoPrevisto { get; set; }
        public decimal SaldoRestante { get; set; }
        public decimal SaldoPercentual { get; set; }

        public decimal PercentualComprometido { get; set; }
        public string MensagemComprometimento { get; set; } = null!;
    }
}
