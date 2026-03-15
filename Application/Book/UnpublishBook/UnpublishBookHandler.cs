using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.UnpublishBook
{
    public class UnpublishBookHandler
    {
        private readonly IBookRepository _repo;

        public UnpublishBookHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int bookId, CancellationToken ct)
        {
            var book = await _repo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new InvalidOperationException("Book not found.");

            if (!book.IsPublished)
                throw new InvalidOperationException("Book is not published.");

            book.Unpublish();
            _repo.Update(book);
            await _repo.SaveChangesAsync(ct);
        }
    }
}