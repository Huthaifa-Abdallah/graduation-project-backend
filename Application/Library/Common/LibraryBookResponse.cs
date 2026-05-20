using System;

namespace Application.Library.Common
{
    public record LibraryBookResponse(
        int BookId,
        string Title,
        string AuthorName,
        string CategoryName,
        int TotalPages,
        string? CoverImageUrl,
        string EpubFileUrl,
        int ViewCount,
        DateTime AddedAt,
        Domain.Entities.UserFavoriteBook.ReadingStatus Status
    );
}
