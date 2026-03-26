using Base.Application.Usuarios.Services;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Usuarios.Commands.AtualizarSenha
{
    public class AtualizarUsuarioSenhaCommandHandler :
            IRequestHandler<AtualizarUsuarioSenhaCommand, bool>
    {
        private readonly IUsuarioWriteRepository _repo;
        private readonly IUnitOfWork _uow;
        private readonly IPasswordEncryptor _encryptor;

        public AtualizarUsuarioSenhaCommandHandler(
            IUsuarioWriteRepository repo,
            IUnitOfWork uow,
            IPasswordEncryptor encryptor)
        {
            _repo = repo;
            _uow = uow;
            _encryptor = encryptor;
        }

        public async Task<bool> Handle(AtualizarUsuarioSenhaCommand cmd, CancellationToken ct)
        {
            var usuario = await _repo.GetByUuidAsync(cmd.UsuarioUuid);
            if (usuario == null)
                return false;

            usuario.AtualizarSenha(_encryptor.Encrypt(cmd.NovaSenha));

            await _uow.BeginTransactionAsync();
            await _repo.UpdateAsync(usuario);
            await _uow.CommitAsync();

            return true;
        }

    }
}

