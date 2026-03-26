using System.Linq.Expressions;

namespace Base.Domain.Specifications.Core
{
    /// <summary>
    /// Specification usada para consultas (Query).
    /// NÃO faz IO, NÃO é async.
    /// Deve ser interpretada pelo Repository.
    /// </summary>
    public interface IQuerySpecification<T>
    {
        Expression<Func<T, bool>> ToExpression();
    }
}