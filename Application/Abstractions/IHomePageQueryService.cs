using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using BookEntity = Domain.Entities.Book.Book;
using CategoryEntity = Domain.Entities.Category.Category;

namespace Application.Abstractions
{
    /// <summary>
    /// Encapsulates home-page data fetching so queries can be executed
    /// in parallel using multiple DbContext instances (thread-safe).
    /// </summary>
    public interface IHomePageQueryService
    {
        Task<HomePageRawData> GetHomePageDataAsync(CancellationToken ct);
    }

    public record HomePageRawData(
        List<BookEntity> TrendingBooks,
        List<BookEntity> NewlyAddedBooks,
        List<BookEntity> RecommendedBooks,
        List<CategoryEntity> Categories,
        List<BookEntity> TopBooksForCategories);
}
