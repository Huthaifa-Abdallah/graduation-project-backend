using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Author.Dashboard
{
    public class GetAuthorDashboardHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;

        public GetAuthorDashboardHandler(IUserRepository userRepo, IBookRepository bookRepo)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
        }

        public async Task<GetAuthorDashboardResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
            {
                throw new NotFoundException("Author Profile not found.");
            }

            // Get all books for the author
            var authorBooks = await _bookRepo.GetByAuthorIdWithReviewsAsync(user.AuthorProfile.Id, includeUnpublished: true, ct);

            var publishedBooks = authorBooks.Where(b => b.IsPublished).ToList();

            var totalPublished = publishedBooks.Count;
            var totalViews = publishedBooks.Sum(b => b.ViewCount);
            var totalReads = publishedBooks.Sum(b => b.ReadCount);

            var performanceDtos = publishedBooks
                .OrderByDescending(b => b.ViewCount)
                .Select(b => new AuthorBookPerformanceDto(
                    b.Id,
                    b.Title,
                    b.ViewCount,
                    b.ReadCount,
                    b.AverageRating,
                    b.RatingsCount,
                    b.Reviews.Count(r => !string.IsNullOrWhiteSpace(r.ReviewText))
                ))
                .ToList();

            return new GetAuthorDashboardResponse(
                TotalPublishedBooks: totalPublished,
                TotalViewsAcrossAllBooks: totalViews,
                TotalReadsAcrossAllBooks: totalReads,
                BooksPerformance: performanceDtos
            );
        }
    }
}
