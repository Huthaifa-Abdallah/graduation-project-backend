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

        public GetAdminDashboardHandler(
            IUserRepository userRepo, 
            IBookRepository bookRepo, 
            IPublisherRequestRepository pubReqRepo)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _pubReqRepo = pubReqRepo;
        }

        public async Task<GetAdminDashboardResponse> Handle(CancellationToken ct)
        {
            var totalUsersTask = _userRepo.CountUsersByRoleAsync(UserRole.Reader, ct);
            var totalAuthorsTask = _userRepo.CountUsersByRoleAsync(UserRole.Author, ct);
            var totalBooksTask = _bookRepo.CountAsync(ct);
            var totalPendingRequestsTask = _pubReqRepo.CountPendingAsync(ct);

            await Task.WhenAll(totalUsersTask, totalAuthorsTask, totalBooksTask, totalPendingRequestsTask);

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
                TotalUsers: totalUsersTask.Result,
                TotalAuthors: totalAuthorsTask.Result,
                TotalBooks: totalBooksTask.Result,
                TotalPendingRequests: totalPendingRequestsTask.Result,
                TopViewedBooks: topViewed,
                TopRatedBooks: topRated
            );
        }
    }
}
