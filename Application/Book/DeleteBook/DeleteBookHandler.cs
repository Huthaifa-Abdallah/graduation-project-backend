using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.DeleteBook
{
    public class DeleteBookHandler
    {
        private readonly IBookRepository _repo;

        public DeleteBookHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int bookId, CancellationToken ct)
        {
            var book = await _repo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new NotFoundException(nameof(book), bookId);

            _repo.Remove(book);
            await _repo.SaveChangesAsync(ct);
        }
    }
}