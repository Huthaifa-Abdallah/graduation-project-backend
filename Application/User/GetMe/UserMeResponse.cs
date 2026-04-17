using Domain.Entities.UserEntity;

namespace Application.User.GetMe
{
    public record ReaderStatsResponse(
        int TokenBalance,
        int TotalTokensEarned,
        int BooksReadCount,
        int TotalReadingTimeMinutes,
        int CurrentStreak,
        int LongestStreak,
        DateTime? LastReadDate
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
        ReaderStatsResponse? ReaderStats,
        AuthorStatsResponse? AuthorStats
    );
}
