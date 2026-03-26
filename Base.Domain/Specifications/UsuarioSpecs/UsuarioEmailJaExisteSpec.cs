using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

namespace Base.Domain.Specifications.UsuarioSpecs
{
    public class UsuarioEmailJaExisteSpec : Specification<Usuario>
    {
        private readonly string _email;

        public UsuarioEmailJaExisteSpec(string email)
        {
            _email = email?.Trim().ToLowerInvariant() ?? throw new ArgumentNullException(nameof(email));
        }

        public override Expression<Func<Usuario, bool>> ToExpression()
            => u => u.Email == _email;
    }
}
