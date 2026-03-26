using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.DespesasFixas.Commands.AtualizarDespesaFixa
{
    public class AtualizarDespesaFixaCommandHandler
        : IRequestHandler<AtualizarDespesaFixaCommand, bool>
    {
        private readonly IDespesaFixaWriteRepository _repo;
        private readonly ICategoriaWriteRepository _categoriaRepo;
        private readonly IUnitOfWork _uow;

        public AtualizarDespesaFixaCommandHandler(
            IDespesaFixaWriteRepository repo,
            ICategoriaWriteRepository categoriaRepo,
            IUnitOfWork uow)
        {
            _repo = repo;
            _categoriaRepo = categoriaRepo;
            _uow = uow;
        }

        public async Task<bool> Handle(
            AtualizarDespesaFixaCommand cmd,
            CancellationToken ct)
        {
            var despesa = await _repo.GetByUuidAsync(cmd.DespesaUuid);
            if (despesa == null)
                return false;


            var categoria = await _categoriaRepo.GetByUuidAsync(cmd.CategoriaUuid) ?? throw new DomainException("Categoria inválida.");

            despesa.Atualizar(   
                categoria.Id,
                cmd.Valor,
                cmd.DiaVencimento                
            );

            await _uow.BeginTransactionAsync();
            await _repo.UpdateAsync(despesa);
            await _uow.CommitAsync();

            return true;
        }
    }
}
