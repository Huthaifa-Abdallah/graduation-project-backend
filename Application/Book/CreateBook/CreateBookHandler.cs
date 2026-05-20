using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Exceptions;
using BookEntity = Domain.Entities.Book.Book;
namespace Application.Book.CreateBook
{
    public class CreateBookHandler
    {
        private readonly IBookRepository _bookRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthorProfileRepository _authorRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ILanguageRepository _languageRepo;

        public CreateBookHandler(
            IBookRepository bookRepo,
            IAuthorProfileRepository authorRepo,
            ICategoryRepository categoryRepo,
            ILanguageRepository languageRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _bookRepo = bookRepo;
            _authorRepo = authorRepo;
            _categoryRepo = categoryRepo;
            _languageRepo = languageRepo;
        }

        public async Task<CreateBookResponse> Handle(CreateBookRequest req, CancellationToken ct)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(req.Title))
                throw new ValidationException("Book title is required.");

            if (string.IsNullOrWhiteSpace(req.Isbn))
                throw new ValidationException("ISBN is required.");

            if (string.IsNullOrWhiteSpace(req.EpubFileUrl))
                throw new ValidationException("EPUB file URL is required.");

            if (req.TotalPages <= 0)
                throw new ValidationException("Total pages must be positive.");

            // Check if author exists
            var author = await _authorRepo.GetByIdAsync(req.AuthorId, ct);
            if (author is null)
                throw new NotFoundException(nameof(author), req.AuthorId);

            // Check if category exists
            var category = await _categoryRepo.GetByIdAsync(req.CategoryId, ct);
            if (category is null)
                throw new NotFoundException(nameof(category), req.CategoryId);

            // Check if language exists
            if (req.LanguageId.HasValue)
            {
                var language = await _languageRepo.GetByIdAsync(req.LanguageId.Value, ct);
                if (language is null)
                    throw new NotFoundException(nameof(language), req.LanguageId.Value);
            }

            var title = req.Title.Trim();

            // Check duplicate title
            var exists = await _bookRepo.TitleExistsAsync(title, excludeBookId: null, ct);
            if (exists)
                throw new ConflictException("Book title already exists.");

            // Create book
            var book = new BookEntity(
                title: title,
                isbn: req.Isbn.Trim(),
                authorId: req.AuthorId,
                categoryId: req.CategoryId,
                totalPages: req.TotalPages,
                epubFileUrl: req.EpubFileUrl.Trim(),
                price: req.Price,
                license: req.License?.Trim(),
                description: req.Description?.Trim(),
                coverImageUrl: req.CoverImageUrl?.Trim(),
                languageId: req.LanguageId,
                publishedYear: req.PublishedYear
            );

            await _bookRepo.AddAsync(book, ct);
            
            // Update author stats (handled in the same transaction)
            author.IncrementBooksSubmitted();

            // Single save changes for atomicity
            await _unitOfWork.SaveChangesAsync(ct);

            return new CreateBookResponse(book.Id);
        }
    }
}