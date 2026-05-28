using Application.Abstractions;
using Domain.Entities.BookComment;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using QuoteEntity = Domain.Entities.Quote.Quote;

namespace Infrastructure.Repos
{
    public class QuoteRepository : IQuoteRepository
    {
        private readonly ApplicationDbContext _db;

        public QuoteRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<QuoteEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.Quotes
                .FirstOrDefaultAsync(q => q.Id == id, ct);
        }

        public Task<List<QuoteEntity>> GetByBookIdAsync(int bookId, CancellationToken ct)
        {
            return _db.Quotes
                .Include(q => q.Book)
                    .ThenInclude(b => b.Category)
                .Where(q => q.BookId == bookId)
                .OrderByDescending(q => q.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<QuoteEntity>> GetByReaderProfileIdAsync(int readerProfileId, CancellationToken ct)
        {
            return _db.Quotes
                .Include(q => q.Book)
                    .ThenInclude(b => b.Category)
                .Where(q => q.ReaderProfileId == readerProfileId)
                .OrderByDescending(q => q.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<(List<QuoteEntity> Items, int TotalCount)> GetPagedQuotesAsync(
            int? bookId,
            int? categoryId,
            int? readerUserId,
            System.DateTime? date,
            string? sortBy,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var query = _db.Quotes
                .Include(q => q.Book)
                    .ThenInclude(b => b.Category)
                .Include(q => q.ReaderProfile)
                    .ThenInclude(r => r.User)
                .Include(q => q.Votes)
                    .ThenInclude(v => v.ReaderProfile)
                .Where(q => q.IsPublic);

            if (bookId.HasValue)
            {
                query = query.Where(q => q.BookId == bookId.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(q => q.Book.CategoryId == categoryId.Value);
            }

            if (readerUserId.HasValue)
            {
                query = query.Where(q => q.ReaderProfile.UserId == readerUserId.Value);
            }

            if (date.HasValue)
            {
                query = query.Where(q => q.CreatedAt.Date == date.Value.Date);
            }

            if (sortBy == "votes")
            {
                query = query.OrderByDescending(q => q.Votes.Count(v => v.VoteType == VoteType.Upvote) - 
                                                    q.Votes.Count(v => v.VoteType == VoteType.Downvote))
                             .ThenByDescending(q => q.CreatedAt);
            }
            else
            {
                query = query.OrderByDescending(q => q.CreatedAt);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<(List<QuoteEntity> Items, int TotalCount)> GetPagedAuthorQuotesAsync(
            int authorId,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var query = _db.Quotes
                .Include(q => q.Book)
                    .ThenInclude(b => b.Category)
                .Include(q => q.ReaderProfile)
                    .ThenInclude(r => r.User)
                .Include(q => q.Votes)
                .Where(q => q.Book.AuthorId == authorId);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(q => q.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<List<Application.Quote.Common.BookQuoteCountDto>> GetAuthorBooksQuoteCountsAsync(
            int authorId,
            CancellationToken ct)
        {
            return await _db.Books
                .Where(b => b.AuthorId == authorId)
                .Select(b => new Application.Quote.Common.BookQuoteCountDto(
                    b.Id,
                    b.Title,
                    b.Quotes.Count()
                ))
                .ToListAsync(ct);
        }

        public async Task AddAsync(QuoteEntity quote, CancellationToken ct)
        {
            await _db.Quotes.AddAsync(quote, ct);
        }

        public void Remove(QuoteEntity quote)
        {
            _db.Quotes.Remove(quote);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
