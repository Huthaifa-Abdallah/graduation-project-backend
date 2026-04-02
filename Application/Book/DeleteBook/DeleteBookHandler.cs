using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.DeleteBook
{
    public class DeleteBookHandler
    {
        private readonly IBookRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteBookHandler(IBookRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int bookId, CancellationToken ct)
        {
            var book = await _repo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new NotFoundException(nameof(book), bookId);

            _repo.Remove(book);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}