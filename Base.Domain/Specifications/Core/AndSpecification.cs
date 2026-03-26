using System.Linq.Expressions;

namespace Base.Domain.Specifications.Core
{
    internal sealed class AndSpecification<T> : Specification<T>
    {
        private readonly IQuerySpecification<T> _left;
        private readonly IQuerySpecification<T> _right;

        public AndSpecification(
            IQuerySpecification<T> left,
            IQuerySpecification<T> right)
        {
            _left = left;
            _right = right;
        }

        public override Expression<Func<T, bool>> ToExpression()
        {
            var leftExpr = _left.ToExpression();
            var rightExpr = _right.ToExpression();

            var param = Expression.Parameter(typeof(T));

            var body = Expression.AndAlso(
                Expression.Invoke(leftExpr, param),
                Expression.Invoke(rightExpr, param)
            );

            return Expression.Lambda<Func<T, bool>>(body, param);
        }
    }
}
