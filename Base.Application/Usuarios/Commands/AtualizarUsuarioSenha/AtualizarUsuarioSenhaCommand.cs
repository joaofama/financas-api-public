using MediatR;

namespace Base.Application.Usuarios.Commands.AtualizarSenha
{
    public record AtualizarUsuarioSenhaCommand(
        Guid UsuarioUuid,
        string SenhaAtual,
        string NovaSenha
    ) : IRequest<bool>;
}



