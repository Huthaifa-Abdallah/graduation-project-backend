using Application.Abstractions;
using Application.Book.Common;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.GetBookById
{
    public class GetBookByIdHandler
    {
        private readonly IBookRepository _repo;

        public GetBookByIdHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<BookResponse> Handle(int bookId, bool incrementViewCount, bool includeUnpublished, CancellationToken ct)
        {
            var book = await _repo.GetByIdWithDetailsAsync(bookId, ct);

            if (book is null)
                throw new NotFoundException(nameof(book), bookId);

            if (!book.IsPublished && !includeUnpublished)
                throw new NotFoundException("Book is not published.");

            // Increment view count if requested
            if (incrementViewCount)
            {
                book.IncrementViewCount();
                _repo.Update(book);
                await _repo.SaveChangesAsync(ct);
            }

            return new BookResponse(
                book.Id,
                book.Title,
                book.Description,
                book.AuthorId,
                $"{book.Author.User.FirstName} {book.Author.User.LastName}",
                book.CategoryId,
                book.Category.Name,
                book.TotalPages,
                book.CoverImageUrl,
                book.EpubFileUrl,
                book.IsPublished,
                book.PublishedAt,
                book.ViewCount,
                book.ReadCount,
                book.CreatedAt
            );
        }
    }
}