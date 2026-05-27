using Application.Abstractions;
using Application.ReaderLevel.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReaderLevel.GetAllReaderLevels
{
    public class GetAllReaderLevelsHandler
    {
        private readonly IReaderLevelRepository _repo;

        public GetAllReaderLevelsHandler(IReaderLevelRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ReaderLevelResponse>> Handle(CancellationToken ct)
        {
            var levels = await _repo.GetAllAsync(ct);

            return levels.Select(l => new ReaderLevelResponse(
                l.Id,
                l.LevelNumber,
                l.Name,
                l.Description,
                l.IconUrl,
                l.MinTokens,
                l.MaxTokens,
                l.IsDefault
            )).ToList();
        }
    }
}
