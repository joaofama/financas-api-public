using MediatR;

namespace Base.Application.Usuarios.Commands.RecuperarSenha
{
    public class RecuperarSenhaCommand : IRequest
    {
        public string Email { get; }

        public RecuperarSenhaCommand(string email)
        {
            Email = email;
        }
    }
}
