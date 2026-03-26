using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.CategoriaSpecs;
using MediatR;

namespace Base.Application.Categorias.Commands.AtualizarCategoria
{
    public class AtualizarCategoriaCommandHandler
        : IRequestHandler<AtualizarCategoriaCommand, bool>
    {
        private readonly ICategoriaWriteRepository _repo;
        private readonly IUnitOfWork _uow;

        public AtualizarCategoriaCommandHandler(
            ICategoriaWriteRepository repo,
            IUnitOfWork uow)
        {
            _repo = repo;
            _uow = uow;
        }

        public async Task<bool> Handle(
            AtualizarCategoriaCommand cmd,
            CancellationToken ct)
        {
            var categoria = await _repo.GetByUuidAsync(cmd.CategoriaUuid);
            if (categoria == null)
                return false;


            var spec = new CategoriaNomePertenceAOutraCategoriaSpec(categoria.UsuarioId, categoria.Uuid, cmd.Nome, categoria.Tipo);

            if (await _repo.ExistsAsync(spec))
                throw new DomainException("Já existe outra categoria com esse nome para este usuário.");


            categoria.AtualizarNome(cmd.Nome, cmd.Icone);

            await _uow.BeginTransactionAsync();
            await _repo.UpdateAsync(categoria);
            await _uow.CommitAsync();

            return true;
        }
    }
}
