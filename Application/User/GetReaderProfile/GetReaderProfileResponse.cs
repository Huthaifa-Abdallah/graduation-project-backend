using System;

namespace Application.User.GetReaderProfile
{
    public record GetReaderProfileResponse(
        int UserId,
        string FirstName,
        string LastName,
        /// <summary>The resolved avatar image URL, or null if no avatar is selected.</summary>
        string? AvatarImageUrl,
        bool IsPrivateProfile,
        // Level Info
        int? LevelNumber,
        string? LevelName,
        string? LevelIconUrl,
        // Stats - will be null if profile is private
        int? TotalReadingTimeMinutes,
        int? BooksReadCount,
        int? CurrentStreak,
        int? LongestStreak,
        int? TokenBalance,
        DateTime? LastReadDate
    );
}
