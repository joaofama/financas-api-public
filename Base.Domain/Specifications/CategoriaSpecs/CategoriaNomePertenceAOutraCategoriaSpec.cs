using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

namespace Base.Domain.Specifications.CategoriaSpecs
{
    public class CategoriaNomePertenceAOutraCategoriaSpec
        : Specification<Categoria>
    {
        private readonly int _usuarioId;
        private readonly Guid _categoriaUuid;
        private readonly string _nome;
        private readonly string _tipo;

        public CategoriaNomePertenceAOutraCategoriaSpec(
            int usuarioId,
            Guid categoriaUuid,
            string nome,
            string tipo)
        {
            _usuarioId = usuarioId;
            _categoriaUuid = categoriaUuid;
            _nome = nome.Trim().ToLowerInvariant();
            _tipo = tipo;
        }

        public override Expression<Func<Categoria, bool>> ToExpression()
            => c =>
                c.UsuarioId == _usuarioId &&
                c.Tipo == _tipo &&
                c.Uuid != _categoriaUuid &&
                c.Nome.ToLower() == _nome;
    }
}
