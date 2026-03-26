using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

namespace Base.Domain.Specifications.CategoriaSpecs
{
    public class CategoriaNomeJaExisteSpec
        : Specification<Categoria>
    {
        private readonly int _usuarioId;
        private readonly string _nome;
        private readonly string _tipo;

        public CategoriaNomeJaExisteSpec(
            int usuarioId,
            string nome,
            string tipo)
        {
            _usuarioId = usuarioId;
            _nome = nome.Trim().ToLowerInvariant();
            _tipo = tipo;
        }

        public override Expression<Func<Categoria, bool>> ToExpression()
            => c =>
                c.UsuarioId == _usuarioId &&
                c.Tipo == _tipo &&
                c.Nome.ToLower() == _nome;
    }
}
