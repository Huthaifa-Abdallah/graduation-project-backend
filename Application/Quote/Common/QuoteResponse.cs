using System;

namespace Application.Quote.Common
{
    public record QuoteResponse(
        int Id,
        int BookId,
        string BookTitle,
        int CategoryId,
        string CategoryName,
        int ReaderProfileId,
        string Content,
        int PageNumber,
        bool IsPublic,
        DateTime CreatedAt
    );
}
