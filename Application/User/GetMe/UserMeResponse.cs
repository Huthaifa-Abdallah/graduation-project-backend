using Domain.Entities.UserEntity;
using System;
using System.Collections.Generic;

namespace Application.User.GetMe
{
    public record WeeklyRitualResponse(
        string Day,
        bool Completed,
        int MinutesRead
    );

    public record CompletedBookResponse(
        int BookId,
        string Title,
        string? CoverImageUrl,
        string AuthorName,
        string CategoryName,
        int TotalPages,
        int TotalReadingTimeMinutes,
        DateTime? CompletedAt
    );

    public record DashboardUserResponse(
        string Name,
        string Email,
        string Level,
        int? LevelNumber,
        string? LevelIconUrl,
        int BooksRead,
        int StreakDays,
        int Tokens,
        string? AvatarImageUrl,
        int DailyGoal
    );

    public record DashboardStatsResponse(
        string TotalReadingTime,
        string AvgSessionTime
    );

    public record ReaderDashboardResponse(
        DashboardUserResponse User,
        DashboardStatsResponse Stats,
        List<WeeklyRitualResponse> WeeklyRituals,
        List<CompletedBookResponse> CompletedBooks
    );

    public record AuthorStatsResponse(
        int TotalBooksPublished,
        int TotalBooksSubmitted,
        bool IsApproved,
        string Bio,
        string? Website
    );

    public record UserMeResponse(
        int Id,
        string FirstName,
        string LastName,
        string Email,
        UserRole Role,
        bool IsEmailVerified,
        bool IsPrivateProfile,
        /// <summary>The resolved avatar image URL from the Avatars referential table.</summary>
        string? AvatarImageUrl,
        DateTime CreatedAt,
        int? ReaderProfileId,
        int? AuthorProfileId,
        ReaderDashboardResponse? ReaderDashboard,
        AuthorStatsResponse? AuthorStats
    );
}
