using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.DespesasFixas.Commands.ExcluirDespesaFixa
{
    public class ExcluirDespesaFixaCommandHandler
        : IRequestHandler<ExcluirDespesaFixaCommand, bool>
    {
        private readonly IDespesaFixaWriteRepository _repo;
        private readonly IUnitOfWork _uow;

        public ExcluirDespesaFixaCommandHandler(
            IDespesaFixaWriteRepository repo,
            IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<bool> Handle(
            ExcluirDespesaFixaCommand cmd,
            CancellationToken ct)
        {
            var despesa = await _repo.GetByUuidAsync(cmd.DespesaUuid);
            if (despesa == null)
                return false;

            await _uow.BeginTransactionAsync();
            await _repo.DeleteAsync(despesa);
            await _uow.CommitAsync();

            return true;
        }
    }
}
