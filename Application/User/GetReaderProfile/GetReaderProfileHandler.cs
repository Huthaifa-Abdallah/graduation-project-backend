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

        public GetReaderProfileHandler(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<GetReaderProfileResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Reader || user.ReaderProfile == null)
            {
                throw new NotFoundException("Reader profile not found.");
            }

            if (user.IsPrivateProfile)
            {
                return new GetReaderProfileResponse(
                    UserId: user.Id,
                    FirstName: user.FirstName,
                    LastName: user.LastName,
                    ProfilePictureUrl: user.ProfilePictureUrl,
                    IsPrivateProfile: true,
                    TotalReadingTimeMinutes: null,
                    BooksReadCount: null,
                    CurrentStreak: null,
                    LongestStreak: null,
                    TokenBalance: null,
                    LastReadDate: null
                );
            }

            return new GetReaderProfileResponse(
                UserId: user.Id,
                FirstName: user.FirstName,
                LastName: user.LastName,
                ProfilePictureUrl: user.ProfilePictureUrl,
                IsPrivateProfile: false,
                TotalReadingTimeMinutes: user.ReaderProfile.TotalReadingTimeMinutes,
                BooksReadCount: user.ReaderProfile.BooksReadCount,
                CurrentStreak: user.ReaderProfile.CurrentStreak,
                LongestStreak: user.ReaderProfile.LongestStreak,
                TokenBalance: user.ReaderProfile.TokenBalance,
                LastReadDate: user.ReaderProfile.LastReadDate
            );
        }
    }
}
