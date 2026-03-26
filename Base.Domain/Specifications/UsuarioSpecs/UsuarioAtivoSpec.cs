using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

namespace Base.Domain.Specifications.UsuarioSpecs
{
    public class UsuarioAtivoSpec : Specification<Usuario>
    {
        public override Expression<Func<Usuario, bool>> ToExpression()
            => u => u.Ativo;
    }
}
