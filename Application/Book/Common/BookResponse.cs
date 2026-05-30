using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.Book.Common
{
    public record BookResponse(
        int Id,
        string Title,
        string? Description,
        int? AuthorId,
        string AuthorName,
        int CategoryId,
        string CategoryName,
        int TotalPages,
        string? CoverImageUrl,
        string? EpubFileUrl,
        string Isbn,
        int? LanguageId,
        string? LanguageName,
        bool IsPublished,
        DateTime? PublishedAt,
        int? PublishedYear,
        int ViewCount,
        int ReadCount,
        DateTime CreatedAt,
        decimal PriceUSD,
        decimal PriceTokens,
        string? License,
        int TextualReviewCount,
        decimal AverageRating,
        int RatingsCount,
        Domain.Entities.UserFavoriteBook.ReadingStatus? LibraryStatus = null
    );
}