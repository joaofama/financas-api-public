using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

public class OrcamentoPorUsuarioCategoriaMesSpec
    : IQuerySpecification<Orcamento>
{
    private readonly int _usuarioId;
    private readonly int _categoriaId;
    private readonly int _ano;
    private readonly int _mes;
    private readonly int? _ignoreId;

    public OrcamentoPorUsuarioCategoriaMesSpec(
        int usuarioId,
        int categoriaId,
        int ano,
        int mes,
        int? ignoreId = null)
    {
        _usuarioId = usuarioId;
        _categoriaId = categoriaId;
        _ano = ano;
        _mes = mes;
        _ignoreId = ignoreId;
    }

    public Expression<Func<Orcamento, bool>> ToExpression()
    {
        return o =>
            o.UsuarioId == _usuarioId &&
            o.CategoriaId == _categoriaId &&
            o.Ano == _ano &&
            o.Mes == _mes &&
            (!_ignoreId.HasValue || o.Id != _ignoreId.Value);
    }
}
