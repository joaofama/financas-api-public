namespace Base.Application.Usuarios.Responses
{
    public class LoginResponse
    {
        public string Token { get; init; } = default!;

        public Guid Uuid { get; init; } = default!;

        public string Nome { get; init; } = default!;

    }
}


