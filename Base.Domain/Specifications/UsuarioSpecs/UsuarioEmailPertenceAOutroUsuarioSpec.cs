using Base.Domain.Aggregates;
using Base.Domain.Specifications.Core;
using System.Linq.Expressions;

namespace Base.Domain.Specifications.UsuarioSpecs
{
    public class UsuarioEmailPertenceAOutroUsuarioSpec : Specification<Usuario>
    {
        private readonly Guid _usuarioUuid;
        private readonly string _email;

        public UsuarioEmailPertenceAOutroUsuarioSpec(Guid usuarioUuid, string email)
        {
            _usuarioUuid = usuarioUuid;
            _email = email.Trim().ToLowerInvariant();
        }

        public override Expression<Func<Usuario, bool>> ToExpression()
            => u => u.Uuid != _usuarioUuid && u.Email == _email;
    }
}
