namespace Base.Api.Requests.Usuarios
{
    public class AtualizarUsuarioSenhaRequest
    {
        public string SenhaAtual { get; set; } = default!;

        public string NovaSenha { get; set; } = default!;
    }
}
