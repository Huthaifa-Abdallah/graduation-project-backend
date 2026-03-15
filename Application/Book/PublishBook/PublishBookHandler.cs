using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.PublishBook
{
    public class PublishBookHandler
    {
        private readonly IBookRepository _bookRepo;
        private readonly IAuthorProfileRepository _authorRepo;

        public PublishBookHandler(
            IBookRepository bookRepo,
            IAuthorProfileRepository authorRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
        }

        public async Task Handle(int bookId, CancellationToken ct)
        {
            var book = await _bookRepo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new InvalidOperationException("Book not found.");

            if (book.IsPublished)
                throw new InvalidOperationException("Book is already published.");

            // Publish the book
            book.Publish();
            _bookRepo.Update(book);
            await _bookRepo.SaveChangesAsync(ct);

            // Update author stats
            var author = await _authorRepo.GetByIdAsync(book.AuthorId, ct);
            if (author != null)
            {
                author.IncrementBooksPublished();
                await _authorRepo.SaveChangesAsync(ct);
            }
        }
    }
}