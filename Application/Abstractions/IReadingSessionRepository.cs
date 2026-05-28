using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using ReadingSessionEntity = Domain.Entities.ReadingSession.ReadingSession;

namespace Application.Abstractions
{
    public interface IReadingSessionRepository
    {
        Task<ReadingSessionEntity?> GetByReaderProfileAndBookAsync(int readerProfileId, int bookId, CancellationToken ct);
        Task AddAsync(ReadingSessionEntity session, CancellationToken ct);
        void Update(ReadingSessionEntity session);
        Task<(List<ReadingSessionEntity> Items, int TotalCount)> GetPagedByReaderProfileIdAsync(int readerProfileId, int pageNumber, int pageSize, bool? completed, CancellationToken ct);
        Task<List<ReadingSessionEntity>> GetByBookIdsAsync(List<int> bookIds, CancellationToken ct);
        Task<List<ReadingSessionEntity>> GetCompletedByUserIdAsync(int userId, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
