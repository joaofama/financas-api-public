namespace Base.Domain.ReadModels.Usuarios
{
    public class UsuarioPerfilReadModel
    {
        public Guid Uuid { get; set; }

        public string Nome { get; set; } = null!;

        public string Email { get; set; } = null!;

        public decimal SaldoInicial { get; set; }

        /// <summary>
        /// Apenas o nome do arquivo salvo (ex: {uuid}.png)
        /// </summary>
        public string? FotoPerfilNome { get; set; }

        public DateTime DataCadastro { get; set; }  
    }
}
