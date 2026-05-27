using Application.Abstractions;
using Application.Exceptions;
using Application.ReaderLevel.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReaderLevel.UpdateReaderLevel
{
    public class UpdateReaderLevelHandler
    {
        private readonly IReaderLevelRepository _repo;

        public UpdateReaderLevelHandler(IReaderLevelRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReaderLevelResponse> Handle(int id, UpdateReaderLevelRequest request, CancellationToken ct)
        {
            var level = await _repo.GetByIdAsync(id, ct);
            if (level == null)
                throw new NotFoundException($"Reader level with ID {id} not found.");

            // Check duplicate level number (excluding current)
            if (await _repo.LevelNumberExistsAsync(request.LevelNumber, id, ct))
                throw new ConflictException($"Level number {request.LevelNumber} already exists.");

            // Check overlapping token ranges (excluding current)
            if (await _repo.HasOverlappingRangeAsync(request.MinTokens, request.MaxTokens, id, ct))
                throw new ConflictException("Token range overlaps with an existing level.");

            level.UpdateInfo(
                request.LevelNumber,
                request.Name,
                request.Description,
                request.IconUrl,
                request.MinTokens,
                request.MaxTokens
            );

            _repo.Update(level);
            await _repo.SaveChangesAsync(ct);

            return new ReaderLevelResponse(
                level.Id,
                level.LevelNumber,
                level.Name,
                level.Description,
                level.IconUrl,
                level.MinTokens,
                level.MaxTokens,
                level.IsDefault
            );
        }
    }
}
