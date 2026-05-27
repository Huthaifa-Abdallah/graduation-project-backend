using Application.Abstractions;
using Application.Exceptions;
using Application.ReaderLevel.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReaderLevel.GetReaderLevelById
{
    public class GetReaderLevelByIdHandler
    {
        private readonly IReaderLevelRepository _repo;

        public GetReaderLevelByIdHandler(IReaderLevelRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReaderLevelResponse> Handle(int id, CancellationToken ct)
        {
            var level = await _repo.GetByIdAsync(id, ct);
            if (level == null)
                throw new NotFoundException($"Reader level with ID {id} not found.");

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
