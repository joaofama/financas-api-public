namespace Base.Domain.ReadModels.Orcamentos
{
    public class OrcamentoCategoriaReadModel
    {
        public Guid CategoriaUuid { get; set; }
        public string Nome { get; set; } = null!;
        public string? Icone { get; set; }
        public string Tipo { get; set; }
        public decimal ValorPrevisto { get; set; }
        public decimal ValorGasto { get; set; }
    }
}
