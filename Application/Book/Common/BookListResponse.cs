using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Book.Common
{
    public record BookListResponse(
        int Id,
        string Title,
        string AuthorName,
        string CategoryName,
        int TotalPages,
        string? CoverImageUrl,
        bool IsPublished,
        int ViewCount,
        decimal PriceUSD,
        decimal PriceTokens,
        Domain.Entities.UserFavoriteBook.ReadingStatus? LibraryStatus = null
    );
}
