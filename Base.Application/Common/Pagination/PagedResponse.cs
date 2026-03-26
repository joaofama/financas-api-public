namespace Base.Application.Common.Pagination
{
    public class PagedResponse<T>
    {
        public IEnumerable<T> Items { get; init; } = [];
        public int Page { get; init; }
        public int PageSize { get; init; }
        public int TotalItems { get; init; }
        public int TotalPages { get; init; }
    }
}

