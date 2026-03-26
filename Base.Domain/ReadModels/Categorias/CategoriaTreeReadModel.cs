namespace Base.Domain.ReadModels.Categorias
{
    public class CategoriaTreeReadModel
    {
        public Guid Uuid { get; set; }
        public string Nome { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Icone { get; set; } = null!;
        public List<CategoriaTreeReadModel> Filhos { get; set; } = new();
    }
}
