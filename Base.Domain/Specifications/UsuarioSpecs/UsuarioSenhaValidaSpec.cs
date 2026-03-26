using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

namespace Base.Domain.Specifications.UsuarioSpecs
{
    public class UsuarioSenhaValidaSpec : Specification<string>
    {
        public override Expression<Func<string, bool>> ToExpression()
            => s => s.Length >= 6;
    }

}
