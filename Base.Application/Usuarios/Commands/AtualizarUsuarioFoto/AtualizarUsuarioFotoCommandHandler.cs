using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Interfaces.Storage;
using MediatR;

namespace Base.Application.Usuarios.Commands.AtualizarFotoPerfil
{
    public class AtualizarUsuarioFotoCommandHandler
        : IRequestHandler<AtualizarUsuarioFotoCommand>
    {
        private readonly IUsuarioWriteRepository _usuarioWrite;
        private readonly IUsuarioFotoStorage _storage;
        private readonly IUnitOfWork _uow;

        public AtualizarUsuarioFotoCommandHandler(
            IUsuarioWriteRepository usuarioWrite,
            IUsuarioFotoStorage storage,
            IUnitOfWork uow)
        {
            _usuarioWrite = usuarioWrite;
            _storage = storage;
            _uow = uow;
        }

        public async Task Handle(
            AtualizarUsuarioFotoCommand request,
            CancellationToken cancellationToken)
        {
            // 1️⃣ Buscar agregado
            var usuario = await _usuarioWrite.GetByUuidAsync(request.UsuarioUuid)
                ?? throw new DomainException("Usuário não encontrado.");

            // 2️⃣ Salvar imagem (infra)
            var nomeArquivo = await _storage.SalvarAsync(
                request.UsuarioUuid,
                request.Conteudo,
                request.Extensao
            );

            // 3️⃣ Atualizar estado do agregado
            usuario.AtualizarFotoPerfil(nomeArquivo);

            // 4️⃣ Persistir
            await _uow.BeginTransactionAsync();
            await _usuarioWrite.UpdateAsync(usuario);
            await _uow.CommitAsync();
        }
    }
}
