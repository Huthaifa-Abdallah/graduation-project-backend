using Application.Abstractions;
using Application.ReadingSession.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReadingSession.GetSessionByBook
{
    public class GetSessionByBookHandler
    {
        private readonly IReadingSessionRepository _sessionRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IBookRepository _bookRepo;

        public GetSessionByBookHandler(
            IReadingSessionRepository sessionRepo,
            IReaderProfileRepository readerRepo,
            IBookRepository bookRepo)
        {
            _sessionRepo = sessionRepo;
            _readerRepo = readerRepo;
            _bookRepo = bookRepo;
        }

        public async Task<ReadingSessionResponse?> Handle(int userId, int bookId, CancellationToken ct)
        {
            // 1. Find reader profile
            var reader = await _readerRepo.GetByUserIdAsync(userId, ct);
            if (reader is null)
                throw new InvalidOperationException("Reader profile not found.");

            // 2. Find existing session
            var session = await _sessionRepo.GetByReaderProfileAndBookAsync(reader.Id, bookId, ct);
            if (session is null)
                return null;

            // 3. Get book details
            var book = await _bookRepo.GetByIdWithDetailsAsync(bookId, ct);

            return new ReadingSessionResponse(
                Id: session.Id,
                BookId: session.BookId,
                BookTitle: book!.Title,
                CoverImageUrl: book.CoverImageUrl,
                AuthorName: book.AuthorId.HasValue && book.Author?.User is not null ? $"{book.Author.User.FirstName} {book.Author.User.LastName}" : (book.ExternalAuthorName ?? "Unknown"),
                CurrentPage: session.CurrentPage,
                TotalPages: session.TotalPages,
                ProgressPercentage: session.GetProgressPercentage(),
                TotalReadingTimeMinutes: session.TotalReadingTimeMinutes,
                IsCompleted: session.IsCompleted,
                StartedAt: session.StartedAt,
                LastReadAt: session.LastReadAt
            );
        }
    }
}
