using System.Collections.Generic;

namespace Application.Author.Statistics
{
    public record BookStatisticsDto(
        int BookId,
        string Title,
        string CategoryName,
        int PurchaseCount,           // = number of ReadingSessions started for this book
        int TotalReadingTimeMinutes  // = sum of ReadingSession.TotalReadingTimeMinutes
    );

    public record GetAuthorStatisticsResponse(
        int TotalPurchases,
        int TotalReadingTimeMinutes,
        List<BookStatisticsDto> Books
    );
}
