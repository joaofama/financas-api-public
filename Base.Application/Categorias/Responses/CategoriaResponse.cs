namespace Base.Application.Categorias.Responses
{
    public class CategoriaResponse
    {
        public Guid Uuid { get; set; }
        public string Nome { get; set; } = null!;
        public string Tipo { get; set; } = null!;
        public string Icone { get; set; } = null!;
        public Guid? CategoriaPaiUuid { get; set; }
    }
}
