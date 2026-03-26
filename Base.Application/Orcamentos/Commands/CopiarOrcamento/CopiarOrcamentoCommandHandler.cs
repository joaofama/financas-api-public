using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Read;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Orcamentos.Commands.CopiarOrcamento
{
    public class CopiarOrcamentoCommandHandler
        : IRequestHandler<CopiarOrcamentoCommand>
    {
        private readonly IOrcamentoReadRepository _readRepository;
        private readonly IOrcamentoWriteRepository _writeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CopiarOrcamentoCommandHandler(IOrcamentoReadRepository readRepository, IOrcamentoWriteRepository writeRepository, IUnitOfWork unitOfWork)
        {
            _readRepository = readRepository;
            _writeRepository = writeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(CopiarOrcamentoCommand request, CancellationToken cancellationToken)
        {
            // 1️⃣ Buscar orçamentos do mês origem
            var orcamentosOrigem = await _readRepository.GetOrcamentosPorMesAsync(request.UsuarioUuid, request.AnoOrigem, request.MesOrigem);

            if (!orcamentosOrigem.Any())
                throw new DomainException("Não existem orçamentos para copiar.");

            // 2️⃣ Verificar se já existe orçamento no destino
            var existeDestino = await _readRepository.ExisteOrcamentoMesAsync(request.UsuarioUuid, request.AnoDestino, request.MesDestino);

            if (existeDestino)
                throw new DomainException("Já existem orçamentos neste mês.");

            // 3️⃣ Copiar
            foreach (var origem in orcamentosOrigem)
            {
                var novo = new Domain.Aggregates.Orcamento(origem.UsuarioId, origem.CategoriaId, request.AnoDestino, request.MesDestino, origem.Tipo, origem.Valor);
                await _writeRepository.AddAsync(novo);
            }

            await _unitOfWork.CommitAsync();
        }
    }
}
