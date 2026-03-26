namespace Base.Domain.Specifications.Core
{
    public interface IBusinessSpecification<T>
    {
        Task<bool> IsSatisfiedBy(T entity);
    }
}
