namespace Application.Quote.VoteOnQuote
{
    public record VoteOnQuoteRequest(
        int UserId,
        int QuoteId,
        byte VoteType
    );
}
