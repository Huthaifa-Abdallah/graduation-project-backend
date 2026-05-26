using System.Collections.Generic;
using Application.Quote.Common;

namespace Application.Quote.GetAuthorQuotesStats
{
    public record AuthorQuotesStatsResponse(
        int TotalQuotesCount,
        List<BookQuoteCountDto> BookQuoteCounts
    );
}
