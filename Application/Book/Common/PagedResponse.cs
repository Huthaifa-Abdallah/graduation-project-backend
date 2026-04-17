namespace Application.Book.Common
{
    public record PagedResponse<T>(
        System.Collections.Generic.List<T> Items,
        int TotalCount,
        int PageNumber,
        int PageSize
    )
    {
        /// <summary>Total number of pages based on TotalCount and PageSize.</summary>
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
    }
}
