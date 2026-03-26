namespace Base.Domain.ReadModels.Orcamentos
{
    public class OrcamentoCopiaReadModel
    {
        public int UsuarioId { get; set; }
        public int CategoriaId { get; set; }
        public string Tipo { get; set; } = null!;
        public decimal Valor { get; set; }
    }
}
