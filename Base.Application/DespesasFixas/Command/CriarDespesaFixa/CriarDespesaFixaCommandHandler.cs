using Base.Application.DespesasFixas.Command.CriarDespesaFixa;
using Base.Domain.Aggregates;
using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

namespace Base.Application.DespesasFixas.Commands.CriarDespesaFixa
{
    public class CriarDespesaFixaCommandHandler
        : IRequestHandler<CriarDespesaFixaCommand, Guid>
    {
        private readonly IDespesaFixaWriteRepository _repo;
        private readonly IUsuarioWriteRepository _usuarioRepo;
        private readonly ICategoriaWriteRepository _categoriaRepo;
        private readonly IUnitOfWork _uow;

        public CriarDespesaFixaCommandHandler(
            IDespesaFixaWriteRepository repo,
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
            CriarDespesaFixaCommand cmd,
            CancellationToken ct)
        {
            var usuario = await _usuarioRepo.GetByUuidAsync(cmd.UsuarioUuid)
                ?? throw new DomainException("Usuário inválido.");

            var categoria = await _categoriaRepo.GetByUuidAsync(cmd.CategoriaUuid)
                ?? throw new DomainException("Categoria inválida.");

            var despesa = new DespesaFixa(
                usuario.Id,     
                categoria.Id,    
                cmd.Valor,
                cmd.DiaVencimento                
            );

            await _uow.BeginTransactionAsync();
            await _repo.AddAsync(despesa);
            await _uow.CommitAsync();

            return despesa.Uuid;
        }
    }
}
