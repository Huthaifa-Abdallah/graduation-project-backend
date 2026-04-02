namespace Application.Book.Common
{
    public record PagedResponse<T>(
        System.Collections.Generic.List<T> Items,
        int TotalCount,
        int PageNumber,
        int PageSize
    );
}
