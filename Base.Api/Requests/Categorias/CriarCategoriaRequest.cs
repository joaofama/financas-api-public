namespace Base.Api.Requests.Categorias
{
    public class CriarCategoriaRequest
    {
        public string Nome { get; set; } = null!;

        /// <summary>
        /// E = Entrada | D = Saida
        /// </summary>
        public string Tipo { get; set; }


        public string Icone { get; set; }

        /// <summary>
        /// Categoria pai (opcional)
        /// </summary>
        public Guid? CategoriaPaiUuid { get; set; }
    }
}
