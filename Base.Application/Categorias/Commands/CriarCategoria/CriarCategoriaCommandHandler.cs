using Base.Domain.Aggregates;
using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.CategoriaSpecs;
using MediatR;

namespace Base.Application.Categorias.Commands.CriarCategoria
{
    public class CriarCategoriaCommandHandler :
      IRequestHandler<CriarCategoriaCommand, Guid>
    {
        private readonly ICategoriaWriteRepository _repo;
        private readonly IUsuarioWriteRepository _usuarioRepo;
        private readonly IUnitOfWork _uow;

        public CriarCategoriaCommandHandler(
            ICategoriaWriteRepository repo,
            IUsuarioWriteRepository usuarioRepo,
            IUnitOfWork uow)
        {
            _repo = repo;
            _usuarioRepo = usuarioRepo;
            _uow = uow;
        }

        public async Task<Guid> Handle(CriarCategoriaCommand cmd, CancellationToken ct)
        {
            var usuario = await _usuarioRepo.GetByUuidAsync(cmd.UsuarioUuid) ?? throw new DomainException("Usuário inválido.");
            int? categoriaPaiId = null;

            if (cmd.CategoriaPaiUuid.HasValue)
            {
                var categoriaPai = await _repo.GetByUuidAsync(cmd.CategoriaPaiUuid.Value) ?? throw new DomainException("Categoria Pai inválido.");

                if (categoriaPai != null)
                    categoriaPaiId = categoriaPai.Id;
            }


            var spec = new CategoriaNomeJaExisteSpec(usuario.Id, cmd.Nome, cmd.Tipo);
            if (await _repo.ExistsAsync(spec))
                throw new DomainException("Já existe uma categoria com esse nome para este usuário.");


            await _uow.BeginTransactionAsync();

            var categoria = new Categoria(
                cmd.Nome,
                cmd.Tipo,
                cmd.Icone,
                usuario.Id,
                categoriaPaiId
            );

            await _repo.AddAsync(categoria);
            await _uow.CommitAsync();

            return categoria.Uuid;
        }
    }

}
