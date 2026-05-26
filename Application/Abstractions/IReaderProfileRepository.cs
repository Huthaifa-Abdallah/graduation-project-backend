using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.ReaderProfile;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IReaderProfileRepository
    {
        Task<ReaderProfile?> GetByIdAsync(int id, CancellationToken ct);
        Task<ReaderProfile?> GetByUserIdAsync(int userId, CancellationToken ct);
        Task AddAsync(ReaderProfile readerProfile, CancellationToken ct);
        void Remove(ReaderProfile readerProfile);
        
        Task<ReadingLog?> GetReadingLogByDateAsync(int readerProfileId, DateTime date, CancellationToken ct);
        Task AddReadingLogAsync(ReadingLog log, CancellationToken ct);
        Task<List<ReadingLog>> GetWeeklyLogsAsync(int readerProfileId, DateTime since, CancellationToken ct);

        Task<int> GetTotalCirculatingTokensAsync(CancellationToken ct);
        Task<double> GetTotalReadingHoursAsync(CancellationToken ct);

        Task SaveChangesAsync(CancellationToken ct);
    }
}