using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Transacoes.Commands.AtualizarTransacao
{
    public class AtualizarTransacaoCommandHandler
        : IRequestHandler<AtualizarTransacaoCommand, bool>
    {
        private readonly ITransacaoWriteRepository _transacaoWrite;
        private readonly ICategoriaWriteRepository _categoriaWrite;
        private readonly IUnitOfWork _uow;

        public AtualizarTransacaoCommandHandler(
            ITransacaoWriteRepository transacaoWrite,
            ICategoriaWriteRepository categoriaWrite,
            IUnitOfWork uow)
        {
            _transacaoWrite = transacaoWrite;
            _categoriaWrite = categoriaWrite;
            _uow = uow;
        }

        public async Task<bool> Handle(AtualizarTransacaoCommand cmd,  CancellationToken ct)
        {

            // 1. Buscar categoria
            var transacao = await _transacaoWrite.GetByUuidAsync(cmd.TransacaoUuid);
            if (transacao == null)
                return false;

            // 2. Buscar categoria
            var categoria = await _categoriaWrite.GetByUuidAsync(cmd.CategoriaUuid) ?? throw new DomainException("Categoria não encontrada.");

            transacao.Atualizar(cmd.Valor, cmd.Data, cmd.Tipo, categoria.Id, cmd.Descricao);

            await _uow.BeginTransactionAsync();
            await _transacaoWrite.UpdateAsync(transacao);
            await _uow.CommitAsync();

            return true;
        }
    }
}
