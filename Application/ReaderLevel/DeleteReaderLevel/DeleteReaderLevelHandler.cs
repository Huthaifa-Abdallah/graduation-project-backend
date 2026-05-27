using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.ReaderLevel.DeleteReaderLevel
{
    public class DeleteReaderLevelHandler
    {
        private readonly IReaderLevelRepository _repo;

        public DeleteReaderLevelHandler(IReaderLevelRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int id, CancellationToken ct)
        {
            var level = await _repo.GetByIdAsync(id, ct);
            if (level == null)
                throw new NotFoundException($"Reader level with ID {id} not found.");

            if (level.IsDefault)
                throw new ConflictException("Cannot delete the default level. Set another level as default first.");

            _repo.Remove(level);
            await _repo.SaveChangesAsync(ct);
        }
    }
}
