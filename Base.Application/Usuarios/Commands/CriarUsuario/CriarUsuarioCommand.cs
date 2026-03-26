using MediatR;

namespace Base.Application.Usuarios.Commands.CriarUsuario
{
    public record CriarUsuarioCommand(
        string Nome,
        string Email,
        string Senha        
    ) : IRequest<Guid>;
}
