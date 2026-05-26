using System;

namespace Application.Quote.GetQuotes
{
    public record GetQuotesRequest(
        int? BookId = null,
        int? CategoryId = null,
        DateTime? Date = null,
        string? SortBy = null,
        int PageNumber = 1,
        int PageSize = 10,
        int? CurrentUserId = null
    );
}
