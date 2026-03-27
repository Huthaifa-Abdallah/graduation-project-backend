using Application.Book.Common;
using System.Collections.Generic;

namespace Application.Book.HomePage
{
    public record HomePageResponse(
        List<BookListResponse> TrendingBooks,
        List<BookListResponse> RecommendedBooks,
        List<BookListResponse> NewlyAddedBooks,
        List<CategoryBooksResponse> Categories
    );

    public record CategoryBooksResponse(
        int CategoryId,
        string CategoryName,
        List<BookListResponse> Books
    );
}