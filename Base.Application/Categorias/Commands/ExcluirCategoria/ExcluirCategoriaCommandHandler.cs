using Base.Application.Categorias.Commands.ExcluirCategoria;
using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using Base.Domain.Specifications.Core;
using MediatR;

public class ExcluirCategoriaCommandHandler
    : IRequestHandler<ExcluirCategoriaCommand, bool>
{
    private readonly ICategoriaWriteRepository _repo;
    private readonly IBusinessSpecification<Guid> _podeExcluirSpec;
    private readonly IUnitOfWork _uow;

    public ExcluirCategoriaCommandHandler(
        ICategoriaWriteRepository repo,
        IBusinessSpecification<Guid> podeExcluirSpec,
        IUnitOfWork uow)
    {
        _repo = repo;
        _podeExcluirSpec = podeExcluirSpec;
        _uow = uow;
    }

    public async Task<bool> Handle(
        ExcluirCategoriaCommand cmd,
        CancellationToken ct)
    {
        var categoria = await _repo.GetByUuidAsync(cmd.CategoriaUuid);
        if (categoria == null)
            return false;

        var podeExcluir =
            await _podeExcluirSpec.IsSatisfiedBy(cmd.CategoriaUuid);

        if (!podeExcluir)
            throw new DomainException(
                "Categoria não pode ser excluída.");

        await _uow.BeginTransactionAsync();
        await _repo.DeleteAsync(categoria);
        await _uow.CommitAsync();

        return true;
    }
}
