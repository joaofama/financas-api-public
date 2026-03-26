using Base.Application.Usuarios.Responses;
using MediatR;

namespace Base.Application.Usuarios.Commands.Login
{
    public class LoginCommand : IRequest<LoginResponse?>
    {
        public string Email { get; }
        public string Senha { get; }       

        public LoginCommand(string email, string senha)
        {
            Email = email;
            Senha = senha;            
        }
    }
}



