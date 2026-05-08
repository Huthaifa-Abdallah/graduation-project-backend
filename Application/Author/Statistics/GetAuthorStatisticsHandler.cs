using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Author.Statistics
{
    public class GetAuthorStatisticsHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IReadingSessionRepository _sessionRepo;

        public GetAuthorStatisticsHandler(
            IUserRepository userRepo,
            IBookRepository bookRepo,
            IReadingSessionRepository sessionRepo)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _sessionRepo = sessionRepo;
        }

        public async Task<GetAuthorStatisticsResponse> Handle(int userId, GetAuthorStatisticsRequest req, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
            {
                throw new NotFoundException("Author Profile not found.");
            }

            // 1. Get author's books (optionally filtered)
            var authorBooks = await _bookRepo.GetByAuthorIdAsync(user.AuthorProfile.Id, includeUnpublished: true, ct);

            if (req.BookId.HasValue)
            {
                authorBooks = authorBooks.Where(b => b.Id == req.BookId.Value).ToList();
            }

            if (req.CategoryId.HasValue)
            {
                authorBooks = authorBooks.Where(b => b.CategoryId == req.CategoryId.Value).ToList();
            }

            var bookIds = authorBooks.Select(b => b.Id).ToList();

            // Early exit: no books means no sessions to aggregate
            if (bookIds.Count == 0)
            {
                return new GetAuthorStatisticsResponse(0, 0, new List<BookStatisticsDto>());
            }

            // 2. Get reading sessions for these books
            var sessions = await _sessionRepo.GetByBookIdsAsync(bookIds, ct);

            // 3. Aggregate statistics
            var bookStats = authorBooks.Select(book =>
            {
                var bookSessions = sessions.Where(s => s.BookId == book.Id).ToList();
                return new BookStatisticsDto(
                    BookId: book.Id,
                    Title: book.Title,
                    CategoryName: book.Category?.Name ?? "Unknown",
                    PurchaseCount: bookSessions.Count,
                    TotalReadingTimeMinutes: bookSessions.Sum(s => s.TotalReadingTimeMinutes)
                );
            }).ToList();

            return new GetAuthorStatisticsResponse(
                TotalPurchases: bookStats.Sum(s => s.PurchaseCount),
                TotalReadingTimeMinutes: bookStats.Sum(s => s.TotalReadingTimeMinutes),
                Books: bookStats
            );
        }
    }
}
