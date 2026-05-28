using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.GetReaderProfile
{
    public class GetReaderProfileHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IReaderLevelRepository _readerLevelRepo;

        public GetReaderProfileHandler(IUserRepository userRepo, IReaderLevelRepository readerLevelRepo)
        {
            _userRepo = userRepo;
            _readerLevelRepo = readerLevelRepo;
        }

        public async Task<GetReaderProfileResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Reader || user.ReaderProfile == null)
            {
                throw new NotFoundException("Reader profile not found.");
            }

            // Resolve the reader's level based on total tokens earned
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
                    LastReadDate: null
                );
            }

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
                LastReadDate: user.ReaderProfile.LastReadDate
            );
        }
    }
}
