namespace Application.Quote.Common
{
    public record BookQuoteCountDto(
        int BookId,
        string BookTitle,
        int QuotesCount
    );
}
