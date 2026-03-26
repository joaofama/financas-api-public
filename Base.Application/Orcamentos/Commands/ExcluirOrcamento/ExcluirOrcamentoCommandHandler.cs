using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Orcamentos.Commands.ExcluirOrcamento
{
    public class ExcluirOrcamentoCommandHandler
        : IRequestHandler<ExcluirOrcamentoCommand>
    {
        private readonly IOrcamentoWriteRepository _orcamentoWrite;
        private readonly IUnitOfWork _unitOfWork;

        public ExcluirOrcamentoCommandHandler(
            IOrcamentoWriteRepository orcamentoWrite,
            IUnitOfWork unitOfWork)
        {
            _orcamentoWrite = orcamentoWrite;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(
            ExcluirOrcamentoCommand request,
            CancellationToken cancellationToken)
        {
            // 🔹 1. Buscar orçamento
            var orcamento = await _orcamentoWrite
                .GetByUuidAsync(request.OrcamentoUuid)
                ?? throw new DomainException("Orçamento não encontrado.");

            // 🔹 2. Remover
            await _orcamentoWrite.DeleteAsync(orcamento);

            // 🔹 3. Commit
            await _unitOfWork.CommitAsync();
        }
    }
}
