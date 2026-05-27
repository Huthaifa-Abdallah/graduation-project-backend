using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.ReaderLevel;

using ReaderLevelEntity = Domain.Entities.ReaderLevel.ReaderLevel;

namespace Application.Abstractions
{
    public interface IReaderLevelRepository
    {
        Task<ReaderLevelEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<ReaderLevelEntity?> GetByLevelNumberAsync(int levelNumber, CancellationToken ct);
        Task<List<ReaderLevelEntity>> GetAllAsync(CancellationToken ct);
        Task<ReaderLevelEntity?> GetDefaultAsync(CancellationToken ct);
        Task<ReaderLevelEntity?> GetLevelForTokensAsync(int totalTokens, CancellationToken ct);
        Task<bool> LevelNumberExistsAsync(int levelNumber, int? excludeId, CancellationToken ct);
        Task<bool> HasOverlappingRangeAsync(int minTokens, int? maxTokens, int? excludeId, CancellationToken ct);
        Task AddAsync(ReaderLevelEntity level, CancellationToken ct);
        void Update(ReaderLevelEntity level);
        void Remove(ReaderLevelEntity level);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
