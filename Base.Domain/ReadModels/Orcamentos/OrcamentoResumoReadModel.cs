namespace Base.Domain.ReadModels.Orcamentos
{
    public class OrcamentoResumoReadModel
    {
        public decimal ReceitasReal { get; set; }
        public decimal ReceitasPrevisto { get; set; }

        public decimal GastosReal { get; set; }
        public decimal GastosPrevisto { get; set; }
    }

}
