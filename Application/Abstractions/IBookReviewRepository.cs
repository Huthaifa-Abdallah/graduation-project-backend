using Domain.Entities.BookReview;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IBookReviewRepository
    {
        Task<BookReview?> GetByReaderProfileAndBookAsync(int readerProfileId, int bookId, CancellationToken ct = default);
        Task<IEnumerable<BookReview>> GetByBookIdAsync(int bookId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task AddAsync(BookReview review, CancellationToken ct = default);
        Task UpdateAsync(BookReview review, CancellationToken ct = default);
        Task DeleteAsync(BookReview review, CancellationToken ct = default);
        Task<int> GetTotalCountByBookIdAsync(int bookId, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
