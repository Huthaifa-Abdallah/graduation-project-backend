using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Exceptions;

namespace Application.Language.DeleteLanguage
{
    public class DeleteLanguageHandler
    {
        private readonly ILanguageRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLanguageHandler(ILanguageRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int id, CancellationToken ct)
        {
            var language = await _repo.GetByIdAsync(id, ct);

            if (language == null)
            {
                throw new NotFoundException(nameof(language), id);
            }

            var bookCount = await _repo.GetBookCountAsync(id, ct);

            if (bookCount > 0)
            {
                throw new ConflictException("Cannot delete language because there are books associated with it.");
            }

            _repo.Remove(language);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
