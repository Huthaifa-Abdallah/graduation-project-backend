using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Library.RemoveFromLibrary
{
    public class RemoveFromLibraryHandler
    {
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IReaderProfileRepository _readerRepo;

        public RemoveFromLibraryHandler(
            IUserFavoriteBookRepository favRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _favRepo = favRepo;
            _readerRepo = readerRepo;
        }

        public async Task Handle(int userId, int bookId, CancellationToken ct)
        {
            // 1. Find the reader profile
            var reader = await _readerRepo.GetByUserIdAsync(userId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Check if it exists in the library
            var exists = await _favRepo.ExistsAsync(reader.Id, bookId, ct);
            if (!exists)
                throw new NotFoundException("Book is not in your library.");

            // 3. Remove
            await _favRepo.RemoveAsync(reader.Id, bookId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
