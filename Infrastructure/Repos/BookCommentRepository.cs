using Application.Abstractions;
using Domain.Entities.BookComment;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class BookCommentRepository : IBookCommentRepository
    {
        private readonly ApplicationDbContext _db;

        public BookCommentRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<BookComment?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _db.BookComments
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public async Task<IEnumerable<BookComment>> GetByBookIdAsync(int bookId, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            return await _db.BookComments
                .Include(c => c.ReaderProfile)
                .ThenInclude(rp => rp.User)
                .Where(c => c.BookId == bookId)
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<int> GetTotalCountByBookIdAsync(int bookId, CancellationToken ct = default)
        {
            return await _db.BookComments
                .Where(c => c.BookId == bookId)
                .CountAsync(ct);
        }

        public async Task AddAsync(BookComment comment, CancellationToken ct = default)
        {
            await _db.BookComments.AddAsync(comment, ct);
        }

        public Task UpdateAsync(BookComment comment, CancellationToken ct = default)
        {
            _db.BookComments.Update(comment);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(BookComment comment, CancellationToken ct = default)
        {
            _db.BookComments.Remove(comment);
            return Task.CompletedTask;
        }
    }
}
