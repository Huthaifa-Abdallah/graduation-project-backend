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
        int AuthorId,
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
        decimal Price,
        decimal EffectivePrice,
        string? License,
        int TextualReviewCount,
        BookDiscountInfo? ActiveDiscount
    );

    /// <summary>
    /// SRS Section 5.1: Discount info shown on book detail page.
    /// </summary>
    public record BookDiscountInfo(
        int DiscountId,
        string DiscountType,
        decimal Percentage,
        DateTime EndDate,
        int? RequiredTokenAmount
    );
}