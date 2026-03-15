using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;
using BookEntity = Domain.Entities.Book.Book;
namespace Application.Book.CreateBook
{
    public class CreateBookHandler
    {
        private readonly IBookRepository _bookRepo;
        private readonly IAuthorProfileRepository _authorRepo;
        private readonly ICategoryRepository _categoryRepo;

        public CreateBookHandler(
            IBookRepository bookRepo,
            IAuthorProfileRepository authorRepo,
            ICategoryRepository categoryRepo)
        {
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<CreateBookResponse> Handle(CreateBookRequest req, CancellationToken ct)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(req.Title))
                throw new ArgumentException("Book title is required.");

            if (string.IsNullOrWhiteSpace(req.EpubFileUrl))
                throw new ArgumentException("EPUB file URL is required.");

            if (req.TotalPages <= 0)
                throw new ArgumentException("Total pages must be positive.");

            // Check if author exists
            var author = await _authorRepo.GetByIdAsync(req.AuthorId, ct);
            if (author is null)
                throw new InvalidOperationException("Author not found.");

            // Check if category exists
            var category = await _categoryRepo.GetByIdAsync(req.CategoryId, ct);
            if (category is null)
                throw new InvalidOperationException("Category not found.");

            var title = req.Title.Trim();

            // Check duplicate title
            var exists = await _bookRepo.TitleExistsAsync(title, excludeBookId: null, ct);
            if (exists)
                throw new InvalidOperationException("Book title already exists.");

            // Create book
            var book = new BookEntity(
                title: title,
                authorId: req.AuthorId,
                categoryId: req.CategoryId,
                totalPages: req.TotalPages,
                epubFileUrl: req.EpubFileUrl.Trim(),
                description: req.Description?.Trim(),
                coverImageUrl: req.CoverImageUrl?.Trim()
            );

            await _bookRepo.AddAsync(book, ct);
            await _bookRepo.SaveChangesAsync(ct);

            // Update author stats
            author.IncrementBooksSubmitted();
            await _authorRepo.SaveChangesAsync(ct);

            return new CreateBookResponse(book.Id);
        }
    }
}