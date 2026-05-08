using System;

namespace Application.Author.Dashboard
{
    public record GetAuthorBooksDto(
        int Id,
        string Title,
        string? CoverImageUrl,
        string CategoryName,
        DateTime CreatedAt,
        bool IsPublished,
        int ViewCount,
        int ReadCount,
        decimal AverageRating
    );
}
