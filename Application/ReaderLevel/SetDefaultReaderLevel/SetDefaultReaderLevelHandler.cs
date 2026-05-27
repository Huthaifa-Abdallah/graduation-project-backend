using Application.Abstractions;
using Application.Exceptions;
using Application.ReaderLevel.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReaderLevel.SetDefaultReaderLevel
{
    public class SetDefaultReaderLevelHandler
    {
        private readonly IReaderLevelRepository _repo;

        public SetDefaultReaderLevelHandler(IReaderLevelRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReaderLevelResponse> Handle(int id, CancellationToken ct)
        {
            var level = await _repo.GetByIdAsync(id, ct);
            if (level == null)
                throw new NotFoundException($"Reader level with ID {id} not found.");

            // Unset the current default
            var currentDefault = await _repo.GetDefaultAsync(ct);
            if (currentDefault != null && currentDefault.Id != id)
            {
                currentDefault.UnsetDefault();
                _repo.Update(currentDefault);
            }

            // Set the new default
            level.SetAsDefault();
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
