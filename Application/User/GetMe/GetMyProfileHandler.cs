using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.GetMe
{
    public class GetMyProfileHandler
    {
        private readonly IUserRepository _userRepo;

        public GetMyProfileHandler(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<UserMeResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);

            if (user is null)
                throw new NotFoundException("User not found.");

            ReaderStatsResponse? readerStats = null;
            if (user.Role == UserRole.Reader && user.ReaderProfile != null)
            {
                readerStats = new ReaderStatsResponse(
                    TokenBalance: user.ReaderProfile.TokenBalance,
                    TotalTokensEarned: user.ReaderProfile.TotalTokensEarned,
                    BooksReadCount: user.ReaderProfile.BooksReadCount,
                    TotalReadingTimeMinutes: user.ReaderProfile.TotalReadingTimeMinutes,
                    CurrentStreak: user.ReaderProfile.CurrentStreak,
                    LongestStreak: user.ReaderProfile.LongestStreak,
                    LastReadDate: user.ReaderProfile.LastReadDate
                );
            }

            AuthorStatsResponse? authorStats = null;
            if (user.Role == UserRole.Author && user.AuthorProfile != null)
            {
                authorStats = new AuthorStatsResponse(
                    TotalBooksPublished: user.AuthorProfile.TotalBooksPublished,
                    TotalBooksSubmitted: user.AuthorProfile.TotalBooksSubmitted,
                    IsApproved: user.AuthorProfile.IsApproved,
                    Bio: user.AuthorProfile.Bio,
                    Website: user.AuthorProfile.Website
                );
            }

            return new UserMeResponse(
                Id: user.Id,
                FirstName: user.FirstName,
                LastName: user.LastName,
                Email: user.Email,
                Role: user.Role,
                IsEmailVerified: user.IsEmailVerified,
                IsPrivateProfile: user.IsPrivateProfile,
                ProfilePictureUrl: user.ProfilePictureUrl,
                CreatedAt: user.CreatedAt,
                ReaderStats: readerStats,
                AuthorStats: authorStats
            );
        }
    }
}
