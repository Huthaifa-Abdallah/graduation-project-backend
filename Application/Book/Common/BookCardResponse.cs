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
        decimal PriceUSD,
        decimal PriceTokens,
        decimal AverageRating,
        Domain.Entities.UserFavoriteBook.ReadingStatus? LibraryStatus = null
    );
}
