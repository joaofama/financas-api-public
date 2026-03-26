using System.Linq.Expressions;

namespace Base.Domain.Specifications.Core
{
    internal sealed class NotSpecification<T> : Specification<T>
    {
        private readonly IQuerySpecification<T> _spec;

        public NotSpecification(IQuerySpecification<T> spec)
        {
            _spec = spec;
        }

        public override Expression<Func<T, bool>> ToExpression()
        {
            var expr = _spec.ToExpression();
            var param = expr.Parameters[0];

            var body = Expression.Not(expr.Body);

            return Expression.Lambda<Func<T, bool>>(body, param);
        }
    }
}
