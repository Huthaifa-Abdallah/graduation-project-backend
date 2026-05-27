using System.Collections.Generic;

namespace Application.Admin.Dashboard
{
    public record BookPerformanceDto(
        int Id,
        string Title,
        int Views,
        int Reads,
        decimal AverageRating
    );

    public record GetAdminDashboardResponse(
        int TotalUsers,
        int TotalAuthors,
        int TotalBooks,
        int TotalPendingRequests,
        int TotalPendingReports,
        int TotalUSDSales,
        int TotalTokenSales,
        decimal TotalUSDRevenue,
        int TotalTokensSpent,
        int TotalTokensCirculating,
        double TotalActiveReadingHours,
        List<BookPerformanceDto> TopViewedBooks,
        List<BookPerformanceDto> TopRatedBooks
    );
}
