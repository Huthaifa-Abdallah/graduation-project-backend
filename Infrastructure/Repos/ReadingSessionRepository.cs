using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using ReadingSessionEntity = Domain.Entities.ReadingSession.ReadingSession;

namespace Infrastructure.Repos
{
    public class ReadingSessionRepository : IReadingSessionRepository
    {
        private readonly ApplicationDbContext _db;

        public ReadingSessionRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<ReadingSessionEntity?> GetByReaderProfileAndBookAsync(int readerProfileId, int bookId, CancellationToken ct)
        {
            return _db.ReadingSessions
                .FirstOrDefaultAsync(s => s.ReaderProfileId == readerProfileId && s.BookId == bookId, ct);
        }

        public async Task AddAsync(ReadingSessionEntity session, CancellationToken ct)
        {
            await _db.ReadingSessions.AddAsync(session, ct);
        }

        public void Update(ReadingSessionEntity session)
        {
            _db.ReadingSessions.Update(session);
        }

        public async Task<(List<ReadingSessionEntity> Items, int TotalCount)> GetPagedByReaderProfileIdAsync(
            int readerProfileId, int pageNumber, int pageSize, bool? completed, CancellationToken ct)
        {
            var query = _db.ReadingSessions
                .Where(s => s.ReaderProfileId == readerProfileId);

            // Optional filter by completion status
            if (completed.HasValue)
            {
                query = query.Where(s => s.IsCompleted == completed.Value);
            }

            var orderedQuery = query
                .Include(s => s.Book)
                    .ThenInclude(b => b.Author)
                        .ThenInclude(a => a.User)
                .Include(s => s.Book)
                    .ThenInclude(b => b.Category)
                .OrderByDescending(s => s.LastReadAt ?? s.StartedAt);

            var totalCount = await query.CountAsync(ct);

            var items = await orderedQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<List<ReadingSessionEntity>> GetByBookIdsAsync(List<int> bookIds, CancellationToken ct)
        {
            return _db.ReadingSessions
                .Where(s => bookIds.Contains(s.BookId))
                .Include(s => s.Book)
                    .ThenInclude(b => b.Category)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<ReadingSessionEntity>> GetCompletedByUserIdAsync(int userId, CancellationToken ct)
        {
            return _db.ReadingSessions
                .Include(s => s.Book)
                .Where(s => s.ReaderProfile.UserId == userId && s.IsCompleted)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
