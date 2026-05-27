using Application.Abstractions;
using Domain.Entities.UserEntity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

// Assuming CQRS direct read for complex aggregations
namespace Application.Admin.Dashboard
{
    public class GetAdminDashboardHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IPublisherRequestRepository _pubReqRepo;
        private readonly IBookPurchaseRepository _purchaseRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IReportRepository _reportRepo;

        public GetAdminDashboardHandler(
            IUserRepository userRepo, 
            IBookRepository bookRepo, 
            IPublisherRequestRepository pubReqRepo,
            IBookPurchaseRepository purchaseRepo,
            IReaderProfileRepository readerRepo,
            IReportRepository reportRepo)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _pubReqRepo = pubReqRepo;
            _purchaseRepo = purchaseRepo;
            _readerRepo = readerRepo;
            _reportRepo = reportRepo;
        }

        public async Task<GetAdminDashboardResponse> Handle(CancellationToken ct)
        {
            var totalUsers = await _userRepo.CountUsersByRoleAsync(UserRole.Reader, ct);
            var totalAuthors = await _userRepo.CountUsersByRoleAsync(UserRole.Author, ct);
            var totalBooks = await _bookRepo.CountAsync(ct);
            var totalPendingRequests = await _pubReqRepo.CountPendingAsync(ct);
            var totalPendingReports = await _reportRepo.CountPendingAsync(ct);
            
            var salesResult = await _purchaseRepo.GetSalesCountAsync(ct);
            var revenueResult = await _purchaseRepo.GetTotalRevenueAsync(ct);
            var totalTokensCirculating = await _readerRepo.GetTotalCirculatingTokensAsync(ct);
            var totalActiveReadingHours = await _readerRepo.GetTotalReadingHoursAsync(ct);

            // Fetch Top Viewed Books
            var trendingBooks = await _bookRepo.GetTrendingBooksAsync(5, ct);
            var topViewed = trendingBooks
                .Select(b => new BookPerformanceDto(
                    b.Id,
                    b.Title,
                    b.ViewCount,
                    b.ReadCount,
                    b.AverageRating
                ))
                .ToList();

            // Fetch Top Rated Books
            var topRatedEntities = await _bookRepo.GetTopRatedBooksAsync(5, ct);
            var topRated = topRatedEntities
                .Select(b => new BookPerformanceDto(
                    b.Id,
                    b.Title,
                    b.ViewCount,
                    b.ReadCount,
                    b.AverageRating
                ))
                .ToList();

            return new GetAdminDashboardResponse(
                TotalUsers: totalUsers,
                TotalAuthors: totalAuthors,
                TotalBooks: totalBooks,
                TotalPendingRequests: totalPendingRequests,
                TotalPendingReports: totalPendingReports,
                TotalUSDSales: salesResult.USDCount,
                TotalTokenSales: salesResult.TokenCount,
                TotalUSDRevenue: revenueResult.USDRevenue,
                TotalTokensSpent: revenueResult.TokensRevenue,
                TotalTokensCirculating: totalTokensCirculating,
                TotalActiveReadingHours: totalActiveReadingHours,
                TopViewedBooks: topViewed,
                TopRatedBooks: topRated
            );
        }
    }
}
