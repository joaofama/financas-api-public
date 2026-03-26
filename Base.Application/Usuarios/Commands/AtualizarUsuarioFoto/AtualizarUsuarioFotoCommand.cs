using MediatR;

namespace Base.Application.Usuarios.Commands.AtualizarFotoPerfil
{
    public class AtualizarUsuarioFotoCommand : IRequest
    {
        public Guid UsuarioUuid { get; }
        public Stream Conteudo { get; }
        public string Extensao { get; }

        public AtualizarUsuarioFotoCommand(
            Guid usuarioUuid,
            Stream conteudo,
            string extensao)
        {
            UsuarioUuid = usuarioUuid;
            Conteudo = conteudo;
            Extensao = extensao;
        }
    }
}
