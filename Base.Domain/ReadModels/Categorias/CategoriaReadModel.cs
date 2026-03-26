namespace Base.Domain.ReadModels.Categorias
{
    public class  CategoriaReadModel
    {
        public Guid Uuid { get; set; }
        public string Nome { get; set; } = null!;
        public string Tipo { get; set; }
        public string Icone { get; set; }
        public Guid? CategoriaPaiUuid { get; set; }
    }
}
