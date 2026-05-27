using Application.Abstractions;
using Application.Exceptions;
using Application.ReaderLevel.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReaderLevel.CreateReaderLevel
{
    public class CreateReaderLevelHandler
    {
        private readonly IReaderLevelRepository _repo;

        public CreateReaderLevelHandler(IReaderLevelRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReaderLevelResponse> Handle(CreateReaderLevelRequest request, CancellationToken ct)
        {
            // Check duplicate level number
            if (await _repo.LevelNumberExistsAsync(request.LevelNumber, null, ct))
                throw new ConflictException($"Level number {request.LevelNumber} already exists.");

            // Check overlapping token ranges
            if (await _repo.HasOverlappingRangeAsync(request.MinTokens, request.MaxTokens, null, ct))
                throw new ConflictException("Token range overlaps with an existing level.");

            // If this is set as default, unset the current default
            if (request.IsDefault)
            {
                var currentDefault = await _repo.GetDefaultAsync(ct);
                if (currentDefault != null)
                {
                    currentDefault.UnsetDefault();
                    _repo.Update(currentDefault);
                }
            }

            var level = new Domain.Entities.ReaderLevel.ReaderLevel(
                request.LevelNumber,
                request.Name,
                request.Description,
                request.IconUrl,
                request.MinTokens,
                request.MaxTokens,
                request.IsDefault
            );

            await _repo.AddAsync(level, ct);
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
