using System;

namespace Application.ReadingSession.Common
{
    public record ReadingSessionResponse(
        int Id,
        int BookId,
        string BookTitle,
        string? CoverImageUrl,
        string AuthorName,
        int CurrentPage,
        int TotalPages,
        int ProgressPercentage,
        int TotalReadingTimeMinutes,
        bool IsCompleted,
        DateTime StartedAt,
        DateTime? LastReadAt,
        int TokensEarned = 0  // tokens earned in this specific update (0 for read-only queries)
    );
}
