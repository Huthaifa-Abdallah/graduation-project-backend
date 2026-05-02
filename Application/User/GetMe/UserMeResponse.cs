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

    public record DashboardUserResponse(
        string Name,
        string Email,
        string Level,
        int BooksRead,
        int StreakDays,
        int Cubes,
        string AvatarEmoji,
        int DailyGoal
    );

    public record DashboardStatsResponse(
        string TotalReadingTime,
        string AvgSessionTime
    );

    public record ReaderDashboardResponse(
        DashboardUserResponse User,
        DashboardStatsResponse Stats,
        List<WeeklyRitualResponse> WeeklyRituals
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
        string? ProfilePictureUrl,
        DateTime CreatedAt,
        ReaderDashboardResponse? ReaderDashboard,
        AuthorStatsResponse? AuthorStats
    );
}
