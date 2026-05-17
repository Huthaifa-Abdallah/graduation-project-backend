namespace Application.Book.Common
{
    /// <summary>
    /// Minimal book data for home page card displays.
    /// Includes the essential fields to render a beautiful card with author and rating.
    /// </summary>
    public record BookCardResponse(
        int Id,
        string Title,
        string AuthorName,
        string? CoverImageUrl,
        decimal Price,
        decimal EffectivePrice,
        decimal? DiscountPercentage,
        string? DiscountType,
        decimal AverageRating
    );
}
