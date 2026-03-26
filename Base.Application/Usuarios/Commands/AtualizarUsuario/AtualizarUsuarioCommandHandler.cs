using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Usuarios.Commands.AtualizarUsuario
{
    public class AtualizarUsuarioCommandHandler
    : IRequestHandler<AtualizarUsuarioCommand>
    {
        private readonly IUsuarioWriteRepository _usuarioWrite;
        private readonly IUnitOfWork _uow;

        public AtualizarUsuarioCommandHandler(
            IUsuarioWriteRepository usuarioWrite,
            IUnitOfWork uow)
        {
            _usuarioWrite = usuarioWrite;
            _uow = uow;
        }

        public async Task Handle(
            AtualizarUsuarioCommand request,
            CancellationToken cancellationToken)
        {
            var usuario = await _usuarioWrite.GetByUuidAsync(request.UsuarioUuid)
                ?? throw new DomainException("Usuário não encontrado.");

            usuario.AtualizarPerfil(
                request.Nome,
                request.Email,
                request.SaldoInicial
            );

            await _uow.BeginTransactionAsync();
            await _usuarioWrite.UpdateAsync(usuario);
            await _uow.CommitAsync();
        }
    }

}
