using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using FavoriteEntity = Domain.Entities.UserFavoriteBook.UserFavoriteBook;

namespace Infrastructure.Repos
{
    public class UserFavoriteBookRepository : IUserFavoriteBookRepository
    {
        private readonly ApplicationDbContext _db;

        public UserFavoriteBookRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<bool> ExistsAsync(int readerProfileId, int bookId, CancellationToken ct)
        {
            return _db.UserFavoriteBooks
                .AnyAsync(f => f.ReaderProfileId == readerProfileId && f.BookId == bookId, ct);
        }

        public Task<FavoriteEntity?> GetAsync(int readerProfileId, int bookId, CancellationToken ct)
        {
            return _db.UserFavoriteBooks
                .FirstOrDefaultAsync(f => f.ReaderProfileId == readerProfileId && f.BookId == bookId, ct);
        }

        public async Task AddAsync(FavoriteEntity favorite, CancellationToken ct)
        {
            await _db.UserFavoriteBooks.AddAsync(favorite, ct);
        }

        public async Task RemoveAsync(int readerProfileId, int bookId, CancellationToken ct)
        {
            var favorite = await GetAsync(readerProfileId, bookId, ct);

            if (favorite is not null)
            {
                _db.UserFavoriteBooks.Remove(favorite);
            }
        }

        public async Task<(List<FavoriteEntity> Items, int TotalCount)> GetLibraryAsync(
            int readerProfileId, Domain.Entities.UserFavoriteBook.ReadingStatus? status, int pageNumber, int pageSize, CancellationToken ct)
        {
            var query = _db.UserFavoriteBooks
                .Where(f => f.ReaderProfileId == readerProfileId)
                .Where(f => f.Book.IsPublished);

            if (status.HasValue)
            {
                query = query.Where(f => f.Status == status.Value);
            }

            query = query
                .Include(f => f.Book)
                    .ThenInclude(b => b.Author)
                        .ThenInclude(a => a.User)
                .Include(f => f.Book)
                    .ThenInclude(b => b.Category)
                .OrderByDescending(f => f.AddedAt);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<Dictionary<int, Domain.Entities.UserFavoriteBook.ReadingStatus>> GetStatusesForBooksAsync(int readerProfileId, List<int> bookIds, CancellationToken ct)
        {
            if (bookIds == null || bookIds.Count == 0)
                return new Dictionary<int, Domain.Entities.UserFavoriteBook.ReadingStatus>();

            return await _db.UserFavoriteBooks
                .Where(f => f.ReaderProfileId == readerProfileId && bookIds.Contains(f.BookId) && f.Book.IsPublished)
                .ToDictionaryAsync(f => f.BookId, f => f.Status, ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
