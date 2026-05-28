using System;
using System.Collections.Generic;

namespace Application.User.GetReaderProfile
{
    public record ReaderCompletedBookDto(
        int BookId,
        string Title,
        string? CoverImageUrl,
        string AuthorName
    );

    public record GetReaderProfileResponse(
        int UserId,
        string FirstName,
        string LastName,
        string? AvatarImageUrl,
        bool IsPrivateProfile,
        int? LevelId,
        int? TotalReadingTimeMinutes,
        int? BooksReadCount,
        int? CurrentStreak,
        int? LongestStreak,
        int? TokenBalance,
        int? TotalTokensEarned,
        DateTime? LastReadDate,
        List<ReaderCompletedBookDto>? CompletedBooks
    );
}
