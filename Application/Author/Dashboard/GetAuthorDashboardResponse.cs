using System.Collections.Generic;

namespace Application.Author.Dashboard
{
    public record GetAuthorDashboardResponse(
        int TotalPublishedBooks,
        int TotalViewsAcrossAllBooks,
        int TotalReadsAcrossAllBooks,
        List<AuthorBookPerformanceDto> BooksPerformance
    );
}
