namespace Base.Api.Requests.Usuarios
{
    public class AtualizarUsuarioRequest
    {
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;        
        public decimal SaldoInicial { get; set; } = default!;
    }
}
