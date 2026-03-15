using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.UpdateBook
{
    public class UpdateBookHandler
    {
        private readonly IBookRepository _bookRepo;
        private readonly ICategoryRepository _categoryRepo;

        public UpdateBookHandler(
            IBookRepository bookRepo,
            ICategoryRepository categoryRepo)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task Handle(int bookId, UpdateBookRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                throw new ArgumentException("Book title is required.");

            if (req.TotalPages <= 0)
                throw new ArgumentException("Total pages must be positive.");

            var book = await _bookRepo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new InvalidOperationException("Book not found.");

            // Check if category exists
            var category = await _categoryRepo.GetByIdAsync(req.CategoryId, ct);
            if (category is null)
                throw new InvalidOperationException("Category not found.");

            var title = req.Title.Trim();

            // Check duplicate title
            var exists = await _bookRepo.TitleExistsAsync(title, excludeBookId: bookId, ct);
            if (exists)
                throw new InvalidOperationException("Book title already exists.");

            book.UpdateInfo(
                title: title,
                description: req.Description?.Trim(),
                categoryId: req.CategoryId,
                totalPages: req.TotalPages,
                coverImageUrl: req.CoverImageUrl?.Trim()
            );

            _bookRepo.Update(book);
            await _bookRepo.SaveChangesAsync(ct);
        }
    }
}