namespace Base.Domain.Core
{
    public abstract class AggregateRoot
    {
        public int Id { get; protected set; }
        public Guid Uuid { get; protected set; } = Guid.NewGuid();
    }
}
