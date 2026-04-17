using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Exceptions;

namespace Application.Language.AddLanguage
{
    public class AddLanguageHandler
    {
        private readonly ILanguageRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public AddLanguageHandler(ILanguageRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(AddLanguageRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                throw new ValidationException("Language name cannot be empty.");
            }

            var name = request.Name.Trim();

            if (await _repo.NameExistsAsync(name, ct))
            {
                throw new ConflictException($"Language '{name}' already exists.");
            }

            var language = new Domain.Entities.Language.Language(name);

            await _repo.AddAsync(language, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
