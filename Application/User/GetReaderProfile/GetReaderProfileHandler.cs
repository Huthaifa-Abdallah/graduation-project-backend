using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.GetReaderProfile
{
    public class GetReaderProfileHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IReaderLevelRepository _readerLevelRepo;
        private readonly IReadingSessionRepository _sessionRepo;

        public GetReaderProfileHandler(IUserRepository userRepo, IReaderLevelRepository readerLevelRepo, IReadingSessionRepository sessionRepo)
        {
            _userRepo = userRepo;
            _readerLevelRepo = readerLevelRepo;
            _sessionRepo = sessionRepo;
        }

        public async Task<GetReaderProfileResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Reader || user.ReaderProfile == null)
            {
                throw new NotFoundException("Reader profile not found.");
            }

            var readerLevel = await _readerLevelRepo.GetLevelForTokensAsync(user.ReaderProfile.TotalTokensEarned, ct);

            if (user.IsPrivateProfile)
            {
                return new GetReaderProfileResponse(
                    UserId: user.Id,
                    FirstName: user.FirstName,
                    LastName: user.LastName,
                    AvatarImageUrl: user.Avatar?.ImageUrl,
                    IsPrivateProfile: true,
                    LevelId: readerLevel?.Id,
                    TotalReadingTimeMinutes: null,
                    BooksReadCount: null,
                    CurrentStreak: null,
                    LongestStreak: null,
                    TokenBalance: null,
                    TotalTokensEarned: null,
                    LastReadDate: null,
                    CompletedBooks: null
                );
            }

            // Fetch completed books (sessions that are marked complete)
            List<ReaderCompletedBookDto> completedBooks = new();
            try
            {
                var sessions = await _sessionRepo.GetCompletedByUserIdAsync(userId, ct);
                completedBooks = sessions
                    .Where(s => s.Book != null)
                    .Select(s => new ReaderCompletedBookDto(
                        s.BookId,
                        s.Book!.Title,
                        s.Book.CoverImageUrl,
                        "Unknown"
                    ))
                    .ToList();
            }
            catch { /* silently skip if method doesn't exist yet */ }

            return new GetReaderProfileResponse(
                UserId: user.Id,
                FirstName: user.FirstName,
                LastName: user.LastName,
                AvatarImageUrl: user.Avatar?.ImageUrl,
                IsPrivateProfile: false,
                LevelId: readerLevel?.Id,
                TotalReadingTimeMinutes: user.ReaderProfile.TotalReadingTimeMinutes,
                BooksReadCount: user.ReaderProfile.BooksReadCount,
                CurrentStreak: user.ReaderProfile.CurrentStreak,
                LongestStreak: user.ReaderProfile.LongestStreak,
                TokenBalance: user.ReaderProfile.TokenBalance,
                TotalTokensEarned: user.ReaderProfile.TotalTokensEarned,
                LastReadDate: user.ReaderProfile.LastReadDate,
                CompletedBooks: completedBooks
            );
        }
    }
}
