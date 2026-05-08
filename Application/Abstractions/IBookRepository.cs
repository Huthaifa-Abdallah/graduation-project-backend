using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;



using BookEntity = Domain.Entities.Book.Book;

namespace Application.Abstractions
{
    public interface IBookRepository
    {
        Task<BookEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<BookEntity?> GetByIdWithDetailsAsync(int id, CancellationToken ct);
        Task<int> CountAsync(CancellationToken ct);
        Task<(List<BookEntity> Items, int TotalCount)> GetPagedBooksAsync(int? categoryId, bool includeUnpublished, int pageNumber, int pageSize, CancellationToken ct);
        Task<List<BookEntity>> GetPublishedAsync(CancellationToken ct);
        Task<List<BookEntity>> GetByAuthorIdAsync(int authorId, bool includeUnpublished, CancellationToken ct);
        Task<List<BookEntity>> GetByAuthorIdWithReviewsAsync(int authorId, bool includeUnpublished, CancellationToken ct);
        Task<List<BookEntity>> GetByCategoryIdAsync(int categoryId, CancellationToken ct);
        Task<(List<BookEntity> Items, int TotalCount)> SearchBooksAsync(string searchTerm, int? categoryId, int? languageId, decimal? minimumRating, int pageNumber, int pageSize, CancellationToken ct);
        Task AddAsync(BookEntity book, CancellationToken ct);
        void Update(BookEntity book);
        void Remove(BookEntity book);
        Task<bool> TitleExistsAsync(string title, int? excludeBookId, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
        Task<List<BookEntity>> GetTrendingBooksAsync(int count, CancellationToken ct);
        Task<List<BookEntity>> GetNewlyAddedBooksAsync(int days, int count, CancellationToken ct);
        Task<List<BookEntity>> GetRecommendedBooksAsync(int count, CancellationToken ct);
        Task<List<BookEntity>> GetTopBooksByCategoriesAsync(List<int> categoryIds, int topCount, CancellationToken ct);
        Task<List<BookEntity>> GetTopRatedBooksAsync(int count, CancellationToken ct);
    }
}