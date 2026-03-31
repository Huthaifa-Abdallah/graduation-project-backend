using System;

namespace Application.Review.Common
{
    public record ReviewResponse(
        int Id,
        int BookId,
        int ReaderProfileId,
        string ReaderName,
        decimal Rating,
        string? ReviewText,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
