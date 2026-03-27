using Application.Abstractions;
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
                .Where(q => q.BookId == bookId)
                .OrderByDescending(q => q.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<QuoteEntity>> GetByReaderProfileIdAsync(int readerProfileId, CancellationToken ct)
        {
            return _db.Quotes
                .Include(q => q.Book)
                .Where(q => q.ReaderProfileId == readerProfileId)
                .OrderByDescending(q => q.CreatedAt)
                .AsNoTracking()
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
