using Base.CrossCutting.Shared.Pagination;

namespace Base.Application.Common.Pagination
{
    public static class PaginationExtensions
    {
        public static PagedResponse<T> ToResponse<T>(
            this PagedResult<T> result)
        {
            return new PagedResponse<T>
            {
                Items = result.Items,
                Page = result.Page,
                PageSize = result.PageSize,
                TotalItems = result.TotalItems,
                TotalPages = result.TotalPages
            };
        }
    }   
}
