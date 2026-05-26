using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.ReaderProfile;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class ReaderProfileRepository : IReaderProfileRepository
    {
        private readonly ApplicationDbContext _db;

        public ReaderProfileRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<ReaderProfile?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.ReaderProfiles
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public Task<ReaderProfile?> GetByUserIdAsync(int userId, CancellationToken ct)
        {
            return _db.ReaderProfiles
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.UserId == userId, ct);
        }

        public async Task AddAsync(ReaderProfile readerProfile, CancellationToken ct)
        {
            await _db.ReaderProfiles.AddAsync(readerProfile, ct);
        }

        public void Remove(ReaderProfile readerProfile)
        {
            _db.ReaderProfiles.Remove(readerProfile);
        }

        public Task<ReadingLog?> GetReadingLogByDateAsync(int readerProfileId, DateTime date, CancellationToken ct)
        {
            var targetDate = date.Date;
            return _db.ReadingLogs
                .FirstOrDefaultAsync(l => l.ReaderProfileId == readerProfileId && l.Date == targetDate, ct);
        }

        public async Task AddReadingLogAsync(ReadingLog log, CancellationToken ct)
        {
            await _db.ReadingLogs.AddAsync(log, ct);
        }

        public Task<List<ReadingLog>> GetWeeklyLogsAsync(int readerProfileId, DateTime since, CancellationToken ct)
        {
            return _db.ReadingLogs
                .Where(l => l.ReaderProfileId == readerProfileId && l.Date >= since.Date)
                .OrderBy(l => l.Date)
                .ToListAsync(ct);
        }

        public async Task<int> GetTotalCirculatingTokensAsync(CancellationToken ct)
        {
            return await _db.ReaderProfiles.SumAsync(r => r.TokenBalance, ct);
        }

        public async Task<double> GetTotalReadingHoursAsync(CancellationToken ct)
        {
            var totalMinutes = await _db.ReaderProfiles.SumAsync(r => r.TotalReadingTimeMinutes, ct);
            return totalMinutes / 60.0;
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}