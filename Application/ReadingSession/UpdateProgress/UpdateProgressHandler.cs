using Application.Abstractions;
using Application.Exceptions;
using Application.ReadingSession.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReadingSession.UpdateProgress
{
    public class UpdateProgressHandler
    {
        private readonly IReadingSessionRepository _sessionRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IBookRepository _bookRepo;

        public UpdateProgressHandler(
            IReadingSessionRepository sessionRepo,
            IReaderProfileRepository readerRepo,
            IBookRepository bookRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _sessionRepo = sessionRepo;
            _readerRepo = readerRepo;
            _bookRepo = bookRepo;
        }

        public async Task<ReadingSessionResponse> Handle(int userId, int bookId, UpdateProgressRequest request, CancellationToken ct)
        {
            // 1. Find reader profile
            var reader = await _readerRepo.GetByUserIdAsync(userId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Find existing session
            var session = await _sessionRepo.GetByReaderProfileAndBookAsync(reader.Id, bookId, ct);
            if (session is null)
                throw new NotFoundException("No reading session found for this book. Please start a session first.");

            if (session.IsCompleted)
                throw new ConflictException("This reading session is already completed.");

            // 3. Check if already completed before this update
            var wasCompleted = session.IsCompleted;

            // 4. Update progress (Domain logic handles validation and IsCompleted flag)
            session.UpdateProgress(request.CurrentPage, request.ReadingTimeMinutes);

            // 5. Update reader profile stats
            if (request.ReadingTimeMinutes > 0)
            {
                reader.AddReadingTime(request.ReadingTimeMinutes);
            }

            // 6. If just completed, increment reader's books read count
            if (!wasCompleted && session.IsCompleted)
            {
                reader.MarkBookAsRead();
            }

            // 7. Get the book for response mapping
            var book = await _bookRepo.GetByIdWithDetailsAsync(bookId, ct);

            // 8. Save all changes in one transaction
            await _unitOfWork.SaveChangesAsync(ct);

            return new ReadingSessionResponse(
                Id: session.Id,
                BookId: session.BookId,
                BookTitle: book!.Title,
                CoverImageUrl: book.CoverImageUrl,
                AuthorName: $"{book.Author.User.FirstName} {book.Author.User.LastName}",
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
