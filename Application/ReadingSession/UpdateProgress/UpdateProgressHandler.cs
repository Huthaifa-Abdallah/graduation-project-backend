using Application.Abstractions;
using Application.Exceptions;
using Application.ReadingSession.Common;
using System;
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
        private readonly IAppSettingRepository _settingRepo;

        public UpdateProgressHandler(
            IReadingSessionRepository sessionRepo,
            IReaderProfileRepository readerRepo,
            IBookRepository bookRepo,
            IAppSettingRepository settingRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _sessionRepo = sessionRepo;
            _readerRepo = readerRepo;
            _bookRepo = bookRepo;
            _settingRepo = settingRepo;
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

            // 5. Update reader profile stats + streak (only if positive reading time)
            var tokensEarned = 0;
            if (request.ReadingTimeMinutes > 0)
            {
                reader.AddReadingTime(request.ReadingTimeMinutes);

                // 6. Calculate tokens based on admin-configured rate
                // Formula: Tokens = Round(TokensPerHour × ReadingTimeMinutes / 60)
                var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerHour, ct);
                var tokensPerHour = int.TryParse(setting?.Value, out var rate) ? rate : 10; // fallback default

                tokensEarned = (int)Math.Round((double)(tokensPerHour * request.ReadingTimeMinutes) / 60.0);

                if (tokensEarned > 0)
                {
                    reader.AddTokens(tokensEarned);
                }

                // Update daily reading log
                var today = DateTime.UtcNow.Date;
                var log = await _readerRepo.GetReadingLogByDateAsync(reader.Id, today, ct);
                if (log == null)
                {
                    log = new Domain.Entities.ReaderProfile.ReadingLog(reader.Id, today, request.ReadingTimeMinutes);
                    await _readerRepo.AddReadingLogAsync(log, ct);
                }
                else
                {
                    log.AddMinutes(request.ReadingTimeMinutes);
                }
            }

            // 7. If just completed, increment reader's books read count
            if (!wasCompleted && session.IsCompleted)
            {
                reader.MarkBookAsRead();
            }

            // 8. Get the book for response mapping
            var book = await _bookRepo.GetByIdWithDetailsAsync(bookId, ct);

            // 9. Save all changes in one atomic transaction
            await _unitOfWork.SaveChangesAsync(ct);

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
                LastReadAt: session.LastReadAt,
                TokensEarned: tokensEarned
            );
        }
    }
}
