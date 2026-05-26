namespace Application.Quote.GetAuthorQuotes
{
    public record GetAuthorQuotesRequest(
        int AuthorId,
        int PageNumber = 1,
        int PageSize = 10
    );
}
