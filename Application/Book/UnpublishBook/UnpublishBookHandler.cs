using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.UnpublishBook
{
    public class UnpublishBookHandler
    {
        private readonly IBookRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public UnpublishBookHandler(IBookRepository repo,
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

            if (!book.IsPublished)
                throw new ConflictException("Book is not published.");

            book.Unpublish();
            _repo.Update(book);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}