namespace Application.Quote.AddQuote
{
    public record AddQuoteRequest(
        int ReaderProfileId,
        int BookId,
        string Content,
        int PageNumber,
        bool IsPublic = true
    );
}
