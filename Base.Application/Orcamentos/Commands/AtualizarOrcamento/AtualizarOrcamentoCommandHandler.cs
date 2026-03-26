using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.Orcamentos.Commands.AtualizarOrcamento
{
    public class AtualizarOrcamentoCommandHandler
        : IRequestHandler<AtualizarOrcamentoCommand>
    {
        private readonly IOrcamentoWriteRepository _orcamentoWrite;
        private readonly ICategoriaWriteRepository _categoriaWrite;
        private readonly IUnitOfWork _uow;

        public AtualizarOrcamentoCommandHandler(
            IOrcamentoWriteRepository orcamentoWrite,
            ICategoriaWriteRepository categoriaWrite,
            IUnitOfWork uow)
        {
            _orcamentoWrite = orcamentoWrite;
            _categoriaWrite = categoriaWrite;
            _uow = uow;
        }

        public async Task Handle(
            AtualizarOrcamentoCommand request,
            CancellationToken cancellationToken)
        {
            // 🔹 1. Buscar orçamento
            var orcamento = await _orcamentoWrite
                .GetByUuidAsync(request.OrcamentoUuid)
                ?? throw new DomainException("Orçamento não encontrado.");

            // 🔹 2. Buscar categoria
            var categoria = await _categoriaWrite
                .GetByUuidAsync(request.CategoriaUuid)
                ?? throw new DomainException("Categoria não encontrada.");

            // 🔹 3. Validar duplicidade (exceto o próprio)
            var exists = await _orcamentoWrite.ExistsAsync(
                new OrcamentoPorUsuarioCategoriaMesSpec(
                    orcamento.UsuarioId,
                    categoria.Id,
                    request.Ano,
                    request.Mes,
                    orcamento.Id // ignora o próprio
                )
            );

            if (exists)
                throw new DomainException("Já existe orçamento para esta categoria neste mês.");

            // 🔹 4. Atualizar entidade
            orcamento.Atualizar(
                categoria.Id,
                request.Ano,
                request.Mes,
                request.Tipo,
                request.Valor
            );

            // 🔹 5. Persistir
            await _orcamentoWrite.UpdateAsync(orcamento);
            await _uow.CommitAsync();
        }
    }
}
