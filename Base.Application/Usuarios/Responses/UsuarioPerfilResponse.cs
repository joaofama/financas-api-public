namespace Base.Application.Usuarios.Responses
{
    public class UsuarioPerfilResponse
    {
        public Guid Uuid { get; set; }

        public string Nome { get; set; } = null!;

        public string Email { get; set; } = null!;

        public decimal SaldoInicial { get; set; }

        public string? FotoPerfilUrl { get; set; }

        public DateTime DataCadastro { get; set; }
    }
}
