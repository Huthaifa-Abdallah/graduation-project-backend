using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using QuoteEntity = Domain.Entities.Quote.Quote;

namespace Application.Abstractions
{
    public interface IQuoteRepository
    {
        Task<QuoteEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<QuoteEntity>> GetByBookIdAsync(int bookId, CancellationToken ct);
        Task<List<QuoteEntity>> GetByReaderProfileIdAsync(int readerProfileId, CancellationToken ct);
        Task<(List<QuoteEntity> Items, int TotalCount)> GetPagedQuotesAsync(
            int? bookId,
            int? categoryId,
            int? readerUserId,
            System.DateTime? date,
            string? sortBy,
            int pageNumber,
            int pageSize,
            CancellationToken ct);
        Task<(List<QuoteEntity> Items, int TotalCount)> GetPagedAuthorQuotesAsync(
            int authorId,
            int pageNumber,
            int pageSize,
            CancellationToken ct);
        Task<List<Application.Quote.Common.BookQuoteCountDto>> GetAuthorBooksQuoteCountsAsync(
            int authorId,
            CancellationToken ct);
        Task AddAsync(QuoteEntity quote, CancellationToken ct);
        void Remove(QuoteEntity quote);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
