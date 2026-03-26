namespace Base.CrossCutting.Shared.Pagination
{
    public record PaginationParams(
           int Page = 1,
           int PageSize = 20
       )
    {
        public int Offset => (Page - 1) * PageSize;
    }
}
