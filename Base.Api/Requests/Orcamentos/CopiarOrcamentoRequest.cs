namespace Base.Api.Requests.Orcamentos
{
    public class CopiarOrcamentoRequest
    {
        public int AnoOrigem { get; set; }
        public int MesOrigem { get; set; }

        public int AnoDestino { get; set; }
        public int MesDestino { get; set; }
    }
}
