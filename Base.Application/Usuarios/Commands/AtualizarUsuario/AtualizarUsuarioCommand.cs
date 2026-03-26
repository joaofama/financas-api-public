using MediatR;

namespace Base.Application.Usuarios.Commands.AtualizarUsuario
{
    public record AtualizarUsuarioCommand(
        Guid UsuarioUuid,
        string Nome,
        string Email,
        decimal SaldoInicial
    ) : IRequest;

}
