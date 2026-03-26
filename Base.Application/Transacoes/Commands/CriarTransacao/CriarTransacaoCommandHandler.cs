using Base.Domain.Aggregates;
using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Transacoes.Commands.CriarTransacao
{
    public class CriarTransacaoCommandHandler
        : IRequestHandler<CriarTransacaoCommand, Guid>
    {
        private readonly ITransacaoWriteRepository _repo;
        private readonly IUsuarioWriteRepository _usuarioRepo;
        private readonly ICategoriaWriteRepository _categoriaRepo;
        private readonly IUnitOfWork _uow;

        public CriarTransacaoCommandHandler(
            ITransacaoWriteRepository repo,
            IUsuarioWriteRepository usuarioRepo,
            ICategoriaWriteRepository categoriaRepo,
            IUnitOfWork uow)
        {
            _repo = repo;
            _usuarioRepo = usuarioRepo;
            _categoriaRepo = categoriaRepo;
            _uow = uow;
        }

        public async Task<Guid> Handle(
            CriarTransacaoCommand cmd,
            CancellationToken ct)
        {

            var usuario = await _usuarioRepo.GetByUuidAsync(cmd.UsuarioUuid) ?? throw new DomainException("Usuário inválido.");
            var categoria = await _categoriaRepo.GetByUuidAsync(cmd.CategoriaUuid) ?? throw new DomainException("Categoria inválido.");           

            await _uow.BeginTransactionAsync();

            var transacao = new Transacao(
                cmd.Valor,
                cmd.Data,
                cmd.Tipo,
                categoriaId: categoria.Id,
                usuarioId: usuario.Id,
                cmd.Descricao
            );

            await _repo.AddAsync(transacao);
            await _uow.CommitAsync();

            return transacao.Uuid;
        }

    }
}
