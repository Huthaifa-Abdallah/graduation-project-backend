using Application.Abstractions;
using Domain.Entities.BookReview;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class BookReviewRepository : IBookReviewRepository
    {
        private readonly ApplicationDbContext _context;

        public BookReviewRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BookReview review, CancellationToken ct = default)
        {
            await _context.BookReviews.AddAsync(review, ct);
        }

        public Task DeleteAsync(BookReview review, CancellationToken ct = default)
        {
            _context.BookReviews.Remove(review);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<BookReview>> GetByBookIdAsync(int bookId, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            return await _context.BookReviews
                .Include(r => r.ReaderProfile)
                    .ThenInclude(rp => rp.User)
                .Where(r => r.BookId == bookId)
                .OrderByDescending(r => r.UpdatedAt ?? r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<BookReview?> GetByReaderProfileAndBookAsync(int readerProfileId, int bookId, CancellationToken ct = default)
        {
            return await _context.BookReviews
                .Include(r => r.ReaderProfile)
                    .ThenInclude(rp => rp.User)
                .FirstOrDefaultAsync(r => r.ReaderProfileId == readerProfileId && r.BookId == bookId, ct);
        }

        public async Task<int> GetTotalCountByBookIdAsync(int bookId, CancellationToken ct = default)
        {
            return await _context.BookReviews
                .Where(r => r.BookId == bookId)
                .CountAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await _context.SaveChangesAsync(ct);
        }

        public Task UpdateAsync(BookReview review, CancellationToken ct = default)
        {
            _context.BookReviews.Update(review);
            return Task.CompletedTask;
        }
    }
}
