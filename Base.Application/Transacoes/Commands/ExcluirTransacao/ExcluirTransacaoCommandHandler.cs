using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Transacoes.Commands.ExcluirTransacao
{
    public class ExcluirTransacaoCommandHandler
        : IRequestHandler<ExcluirTransacaoCommand, bool>
    {
        private readonly ITransacaoWriteRepository _repo;
        private readonly IUnitOfWork _uow;

        public ExcluirTransacaoCommandHandler(
            ITransacaoWriteRepository repo,
            IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<bool> Handle(
            ExcluirTransacaoCommand cmd,
            CancellationToken ct)
        {
            var transacao = await _repo.GetByUuidAsync(cmd.TransacaoUuid);
            if (transacao == null)
                return false;

            await _uow.BeginTransactionAsync();
            await _repo.DeleteAsync(transacao);
            await _uow.CommitAsync();

            return true;
        }
    }
}
