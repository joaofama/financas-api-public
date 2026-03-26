namespace Base.Application.Usuarios.Responses
{
    public class UsuarioResponse
    {
        public Guid Uuid { get; set; }
        public string Nome { get; set; } = default!;
        public string Email { get; set; } = default!;                
    }
}
