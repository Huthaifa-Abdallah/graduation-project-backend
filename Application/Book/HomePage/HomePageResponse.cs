using Application.Book.Common;
using System.Collections.Generic;

namespace Application.Book.HomePage
{
    public record HomePageResponse(
        List<BookCardResponse> TrendingBooks,
        List<BookCardResponse> RecommendedBooks,
        List<BookCardResponse> NewlyAddedBooks,
        List<CategoryBooksResponse> Categories
    );

    public record CategoryBooksResponse(
        int CategoryId,
        string CategoryName,
        List<BookCardResponse> Books
    );
}