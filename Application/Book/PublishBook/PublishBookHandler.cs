using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.PublishBook
{
    public class PublishBookHandler
    {
        private readonly IBookRepository _bookRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthorProfileRepository _authorRepo;

        public PublishBookHandler(
            IBookRepository bookRepo,
            IAuthorProfileRepository authorRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
        }

        public async Task Handle(int bookId, CancellationToken ct)
        {
            var book = await _bookRepo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new NotFoundException(nameof(book), bookId);

            // Domain method validates IsPublished and throws if already published
            book.Publish();

            // Update author stats in the same transaction
            var author = await _authorRepo.GetByIdAsync(book.AuthorId, ct);
            if (author != null)
            {
                author.IncrementBooksPublished();
            }

            // Single atomic save
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}