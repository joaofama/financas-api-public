namespace Base.Application.Dashboards.Responses
{
    public class DashboardOrcamentoCategoriaResponse
    {
        public Guid CategoriaUuid { get; set; }
        public string Nome { get; set; } = null!;
        public string? Icone { get; set; }

        public string Tipo { get; set; }

        public decimal ValorPrevisto { get; set; }
        public decimal ValorGasto { get; set; }

        public decimal SaldoRestante { get; set; }
        public decimal PercentualConsumido { get; set; }

        /// <summary>
        /// DENTRO | ATENCAO | ESTOURADO
        /// </summary>
        public string Status { get; set; } = null!;
    }
}
