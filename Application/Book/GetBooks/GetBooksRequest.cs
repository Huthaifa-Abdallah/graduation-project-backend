namespace Application.Book.GetBooks
{
    public record GetBooksRequest(
        int? CategoryId = null,
        bool IncludeUnpublished = false,
        int PageNumber = 1,
        int PageSize = 10
    );
}
