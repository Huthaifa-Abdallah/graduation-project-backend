using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.ReaderLevel;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class ReaderLevelRepository : IReaderLevelRepository
    {
        private readonly ApplicationDbContext _db;

        public ReaderLevelRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<ReaderLevel?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.ReaderLevels
                .FirstOrDefaultAsync(rl => rl.Id == id, ct);
        }

        public Task<ReaderLevel?> GetByLevelNumberAsync(int levelNumber, CancellationToken ct)
        {
            return _db.ReaderLevels
                .FirstOrDefaultAsync(rl => rl.LevelNumber == levelNumber, ct);
        }

        public Task<List<ReaderLevel>> GetAllAsync(CancellationToken ct)
        {
            return _db.ReaderLevels
                .OrderBy(rl => rl.LevelNumber)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<ReaderLevel?> GetDefaultAsync(CancellationToken ct)
        {
            return _db.ReaderLevels
                .FirstOrDefaultAsync(rl => rl.IsDefault, ct);
        }

        public async Task<ReaderLevel?> GetLevelForTokensAsync(int totalTokens, CancellationToken ct)
        {
            // Find the level where totalTokens falls within [MinTokens, MaxTokens]
            // MaxTokens == null means the highest level (no upper bound)
            var level = await _db.ReaderLevels
                .Where(rl => totalTokens >= rl.MinTokens
                    && (rl.MaxTokens == null || totalTokens <= rl.MaxTokens))
                .OrderByDescending(rl => rl.MinTokens)
                .FirstOrDefaultAsync(ct);

            // Fallback to default level if no matching range found
            if (level == null)
                level = await GetDefaultAsync(ct);

            return level;
        }

        public Task<bool> LevelNumberExistsAsync(int levelNumber, int? excludeId, CancellationToken ct)
        {
            var query = _db.ReaderLevels.Where(rl => rl.LevelNumber == levelNumber);

            if (excludeId.HasValue)
                query = query.Where(rl => rl.Id != excludeId.Value);

            return query.AnyAsync(ct);
        }

        public Task<bool> HasOverlappingRangeAsync(int minTokens, int? maxTokens, int? excludeId, CancellationToken ct)
        {
            var query = _db.ReaderLevels.AsQueryable();

            if (excludeId.HasValue)
                query = query.Where(rl => rl.Id != excludeId.Value);

            // A range [minTokens, maxTokens] overlaps with existing [rl.MinTokens, rl.MaxTokens] if:
            // new.min <= existing.max AND new.max >= existing.min
            // Handle null MaxTokens (unbounded upper end)
            query = query.Where(rl =>
                (maxTokens == null || rl.MinTokens <= maxTokens)
                && (rl.MaxTokens == null || minTokens <= rl.MaxTokens));

            return query.AnyAsync(ct);
        }

        public async Task AddAsync(ReaderLevel level, CancellationToken ct)
        {
            await _db.ReaderLevels.AddAsync(level, ct);
        }

        public void Update(ReaderLevel level)
        {
            _db.ReaderLevels.Update(level);
        }

        public void Remove(ReaderLevel level)
        {
            _db.ReaderLevels.Remove(level);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
