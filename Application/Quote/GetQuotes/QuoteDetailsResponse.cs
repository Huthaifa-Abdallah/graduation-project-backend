using System;

namespace Application.Quote.GetQuotes
{
    public record QuoteDetailsResponse(
        int Id,
        int BookId,
        string BookTitle,
        int CategoryId,
        string CategoryName,
        int ReaderProfileId,
        int UserId,
        string ReaderName,
        string Content,
        int PageNumber,
        bool IsPublic,
        DateTime CreatedAt,
        int Upvotes,
        int Downvotes,
        byte? CurrentUserVote
    );
}
