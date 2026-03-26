using Base.Application.Orcamentos.Commands.CriarOrcamento;
using Base.Domain.Aggregates;
using Base.Domain.Exceptions;
using Base.Domain.Interfaces.Repositories.Write;
using MediatR;

public class CriarOrcamentoCommandHandler
    : IRequestHandler<CriarOrcamentoCommand, Guid>
{
    private readonly IUsuarioWriteRepository _usuarioWrite;
    private readonly ICategoriaWriteRepository _categoriaWrite;
    private readonly IOrcamentoWriteRepository _orcamentoWrite;
    private readonly IUnitOfWork _uow;

    public CriarOrcamentoCommandHandler(
        IUsuarioWriteRepository usuarioWrite,
        ICategoriaWriteRepository categoriaWrite,
        IOrcamentoWriteRepository orcamentoWrite,
        IUnitOfWork uow)
    {
        _usuarioWrite = usuarioWrite;
        _categoriaWrite = categoriaWrite;
        _orcamentoWrite = orcamentoWrite;
        _uow = uow;
    }

    public async Task<Guid> Handle(
        CriarOrcamentoCommand request,
        CancellationToken cancellationToken)
    {
        // ✅ 1. Buscar agregados (não read models)
        var usuario = await _usuarioWrite.GetByUuidAsync(request.UsuarioUuid)
            ?? throw new DomainException("Usuário não encontrado.");

        var categoria = await _categoriaWrite.GetByUuidAsync(request.CategoriaUuid)
            ?? throw new DomainException("Categoria não encontrada.");

        // ✅ 2. Validar duplicidade
        var exists = await _orcamentoWrite.ExistsAsync(
            new OrcamentoPorUsuarioCategoriaMesSpec(
                usuario.Id,
                categoria.Id,
                request.Ano,
                request.Mes)
        );

        if (exists)
            throw new DomainException("Já existe orçamento para esta categoria neste mês.");

        // ✅ 3. Criar agregado
        var orcamento = new Orcamento(
            usuario.Id,
            categoria.Id,
            request.Ano,
            request.Mes,
            request.Tipo,
            request.Valor
        );

        // ✅ 4. Persistir
        await _orcamentoWrite.AddAsync(orcamento);
        await _uow.CommitAsync();

        return orcamento.Uuid;
    }
}
