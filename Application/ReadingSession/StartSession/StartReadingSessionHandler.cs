using Application.Abstractions;
using Application.Exceptions;
using Application.ReadingSession.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

using ReadingSessionEntity = Domain.Entities.ReadingSession.ReadingSession;

namespace Application.ReadingSession.StartSession
{
    public class StartReadingSessionHandler
    {
        private readonly IReadingSessionRepository _sessionRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public StartReadingSessionHandler(
            IReadingSessionRepository sessionRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _sessionRepo = sessionRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
        }

        public async Task<ReadingSessionResponse> Handle(int userId, int bookId, CancellationToken ct)
        {
            // 1. Find reader profile
            var reader = await _readerRepo.GetByUserIdAsync(userId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Validate book exists and is published
            var book = await _bookRepo.GetByIdWithDetailsAsync(bookId, ct);
            if (book is null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            // 3. Check if a session already exists → return it (resume)
            var existingSession = await _sessionRepo.GetByReaderProfileAndBookAsync(reader.Id, bookId, ct);
            if (existingSession is not null)
            {
                return MapToResponse(existingSession, book);
            }

            // 4. Create new session
            var session = new ReadingSessionEntity(reader.Id, bookId, book.TotalPages);
            await _sessionRepo.AddAsync(session, ct);

            // 5. Increment book read count
            book.IncrementReadCount();

            await _unitOfWork.SaveChangesAsync(ct);

            return MapToResponse(session, book);
        }

        private static ReadingSessionResponse MapToResponse(
            ReadingSessionEntity session,
            Domain.Entities.Book.Book book)
        {
            return new ReadingSessionResponse(
                Id: session.Id,
                BookId: session.BookId,
                BookTitle: book.Title,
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
