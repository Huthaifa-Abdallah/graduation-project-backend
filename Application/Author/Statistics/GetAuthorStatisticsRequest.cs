namespace Application.Author.Statistics
{
    public record GetAuthorStatisticsRequest(
        int? BookId,          // null = all books
        int? CategoryId       // null = all categories
    );
}
