using System.Linq.Expressions;

namespace Base.Domain.Specifications.Core
{
    public static class ExpressionExtensions
    {
        // Combina duas expressões com AndAlso
        public static Expression<Func<T, bool>> AndAlso<T>(
            this Expression<Func<T, bool>> left,
            Expression<Func<T, bool>> right)
        {
            var param = Expression.Parameter(typeof(T));
            var leftBody = ReplaceParameter(left.Body, left.Parameters[0], param);
            var rightBody = ReplaceParameter(right.Body, right.Parameters[0], param);
            var body = Expression.AndAlso(leftBody, rightBody);
            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        // Combina duas expressões com OrElse
        public static Expression<Func<T, bool>> OrElse<T>(
            this Expression<Func<T, bool>> left,
            Expression<Func<T, bool>> right)
        {
            var param = Expression.Parameter(typeof(T));
            var leftBody = ReplaceParameter(left.Body, left.Parameters[0], param);
            var rightBody = ReplaceParameter(right.Body, right.Parameters[0], param);
            var body = Expression.OrElse(leftBody, rightBody);
            return Expression.Lambda<Func<T, bool>>(body, param);
        }

        private static Expression ReplaceParameter(Expression expression, ParameterExpression toReplace, ParameterExpression replaceWith)
        {
            return new ParameterReplaceVisitor(toReplace, replaceWith).Visit(expression);
        }

        private class ParameterReplaceVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression _oldParameter;
            private readonly ParameterExpression _newParameter;

            public ParameterReplaceVisitor(ParameterExpression oldParameter, ParameterExpression newParameter)
            {
                _oldParameter = oldParameter;
                _newParameter = newParameter;
            }

            protected override Expression VisitParameter(ParameterExpression node)
                => node == _oldParameter ? _newParameter : base.VisitParameter(node);
        }
    }
}
