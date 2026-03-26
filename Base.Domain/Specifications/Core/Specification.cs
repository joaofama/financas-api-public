using System.Linq.Expressions;

namespace Base.Domain.Specifications.Core
{
    public abstract class Specification<T> : IQuerySpecification<T>
    {
        public abstract Expression<Func<T, bool>> ToExpression();

        public Specification<T> And(IQuerySpecification<T> other)
            => new AndSpecification<T>(this, other);

        public Specification<T> Or(IQuerySpecification<T> other)
            => new OrSpecification<T>(this, other);

        public Specification<T> Not()
            => new NotSpecification<T>(this);
    }
}
