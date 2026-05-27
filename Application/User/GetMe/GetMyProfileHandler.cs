using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.GetMe
{
    public class GetMyProfileHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IReadingSessionRepository _readingSessionRepo;
        private readonly IReaderLevelRepository _readerLevelRepo;

        public GetMyProfileHandler(
            IUserRepository userRepo, 
            IReaderProfileRepository readerRepo,
            IReadingSessionRepository readingSessionRepo,
            IReaderLevelRepository readerLevelRepo)
        {
            _userRepo = userRepo;
            _readerRepo = readerRepo;
            _readingSessionRepo = readingSessionRepo;
            _readerLevelRepo = readerLevelRepo;
        }

        public async Task<UserMeResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);

            if (user is null)
                throw new NotFoundException("User not found.");

            ReaderDashboardResponse? readerDashboard = null;
            if (user.Role == UserRole.Reader && user.ReaderProfile != null)
            {
                var reader = user.ReaderProfile;

                // 1. User Info — resolve level from tokens
                var readerLevel = await _readerLevelRepo.GetLevelForTokensAsync(reader.TotalTokensEarned, ct);
                var levelName = readerLevel?.Name ?? "New Reader";
                var levelNumber = readerLevel?.LevelNumber;
                var levelIconUrl = readerLevel?.IconUrl;

                var userDashboard = new DashboardUserResponse(
                    Name: $"{user.FirstName} {user.LastName}",
                    Email: user.Email,
                    Level: levelName,
                    LevelNumber: levelNumber,
                    LevelIconUrl: levelIconUrl,
                    BooksRead: reader.BooksReadCount,
                    StreakDays: reader.CurrentStreak,
                    Tokens: reader.TokenBalance,
                    AvatarImageUrl: user.Avatar?.ImageUrl,
                    DailyGoal: reader.DailyGoal
                );

                // 2. Stats
                var hours = reader.TotalReadingTimeMinutes / 60;
                var minutes = reader.TotalReadingTimeMinutes % 60;
                var totalReadingTime = hours > 0 ? $"{hours}h {minutes}m" : $"{minutes}m";

                // Avg session time
                var avgMinutes = reader.BooksReadCount > 0 ? reader.TotalReadingTimeMinutes / Math.Max(1, reader.BooksReadCount) : reader.TotalReadingTimeMinutes;
                var avgSessionTime = $"{avgMinutes}m";

                var statsDashboard = new DashboardStatsResponse(
                    TotalReadingTime: totalReadingTime,
                    AvgSessionTime: avgSessionTime
                );

                // 3. Weekly Rituals
                var today = DateTime.UtcNow.Date;
                var since = today.AddDays(-6);
                var logs = await _readerRepo.GetWeeklyLogsAsync(reader.Id, since, ct);

                var weeklyRituals = new List<WeeklyRitualResponse>();
                for (int i = 0; i < 7; i++)
                {
                    var date = since.AddDays(i);
                    var dayName = date.ToString("ddd");
                    var log = logs.FirstOrDefault(l => l.Date == date);
                    var mins = log?.MinutesRead ?? 0;
                    
                    weeklyRituals.Add(new WeeklyRitualResponse(
                        Day: dayName,
                        Completed: mins >= reader.DailyGoal,
                        MinutesRead: mins
                    ));
                }

                // 4. Completed Books
                var (completedSessions, _) = await _readingSessionRepo.GetPagedByReaderProfileIdAsync(
                    readerProfileId: reader.Id,
                    pageNumber: 1,
                    pageSize: 10, // Get the 10 most recently completed books
                    completed: true,
                    ct: ct
                );

                var completedBooks = completedSessions.Select(s => new CompletedBookResponse(
                    BookId: s.BookId,
                    Title: s.Book.Title,
                    CoverImageUrl: s.Book.CoverImageUrl,
                    AuthorName: $"{s.Book.Author.User.FirstName} {s.Book.Author.User.LastName}",
                    CategoryName: s.Book.Category.Name,
                    TotalPages: s.TotalPages,
                    TotalReadingTimeMinutes: s.TotalReadingTimeMinutes,
                    CompletedAt: s.LastReadAt
                )).ToList();

                readerDashboard = new ReaderDashboardResponse(
                    User: userDashboard,
                    Stats: statsDashboard,
                    WeeklyRituals: weeklyRituals,
                    CompletedBooks: completedBooks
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
                AvatarImageUrl: user.Avatar?.ImageUrl,
                CreatedAt: user.CreatedAt,
                ReaderProfileId: user.Role == UserRole.Reader ? user.ReaderProfile?.Id : null,
                AuthorProfileId: user.Role == UserRole.Author ? user.AuthorProfile?.Id : null,
                ReaderDashboard: readerDashboard,
                AuthorStats: authorStats
            );
        }
    }
}
