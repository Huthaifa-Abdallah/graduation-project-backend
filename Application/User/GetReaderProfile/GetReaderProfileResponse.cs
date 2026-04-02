using System;

namespace Application.User.GetReaderProfile
{
    public record GetReaderProfileResponse(
        int UserId,
        string FirstName,
        string LastName,
        string? ProfilePictureUrl,
        bool IsPrivateProfile,
        // Stats - will be null if profile is private
        int? TotalReadingTimeMinutes,
        int? BooksReadCount,
        int? CurrentStreak,
        int? LongestStreak,
        int? TokenBalance,
        DateTime? LastReadDate
    );
}
