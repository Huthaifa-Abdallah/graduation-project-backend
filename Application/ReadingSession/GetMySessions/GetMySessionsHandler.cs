using Application.Abstractions;
using Application.Book.Common;
using Application.ReadingSession.Common;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReadingSession.GetMySessions
{
    public class GetMySessionsHandler
    {
        private readonly IReadingSessionRepository _sessionRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public GetMySessionsHandler(
            IReadingSessionRepository sessionRepo,
            IReaderProfileRepository readerRepo)
        {
            _sessionRepo = sessionRepo;
            _readerRepo = readerRepo;
        }

        public async Task<PagedResponse<ReadingSessionResponse>> Handle(GetMySessionsRequest request, CancellationToken ct)
        {
            // 1. Find reader profile
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader is null)
                throw new InvalidOperationException("Reader profile not found.");

            // 2. Pagination defaults
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100;

            // 3. Get paged sessions
            var (items, totalCount) = await _sessionRepo.GetPagedByReaderProfileIdAsync(
                reader.Id, pageNumber, pageSize, request.Completed, ct);

            var responses = items.Select(s => new ReadingSessionResponse(
                Id: s.Id,
                BookId: s.BookId,
                BookTitle: s.Book.Title,
                CoverImageUrl: s.Book.CoverImageUrl,
                AuthorName: s.Book.AuthorId.HasValue && s.Book.Author?.User is not null ? $"{s.Book.Author.User.FirstName} {s.Book.Author.User.LastName}" : (s.Book.ExternalAuthorName ?? "Unknown"),
                CurrentPage: s.CurrentPage,
                TotalPages: s.TotalPages,
                ProgressPercentage: s.GetProgressPercentage(),
                TotalReadingTimeMinutes: s.TotalReadingTimeMinutes,
                IsCompleted: s.IsCompleted,
                StartedAt: s.StartedAt,
                LastReadAt: s.LastReadAt
            )).ToList();

            return new PagedResponse<ReadingSessionResponse>(responses, totalCount, pageNumber, pageSize);
        }
    }
}
