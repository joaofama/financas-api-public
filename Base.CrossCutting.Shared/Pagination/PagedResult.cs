namespace Base.CrossCutting.Shared.Pagination
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; init; } = [];
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalItems { get; init; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    }
}
