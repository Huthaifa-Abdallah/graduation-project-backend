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

            if (!req.AuthorId.HasValue && string.IsNullOrWhiteSpace(req.ExternalAuthorName))
                throw new ValidationException("Either AuthorId or ExternalAuthorName must be provided.");

            // Check if author exists (if provided)
            Domain.Entities.AuthorProfile.AuthorProfile? author = null;
            if (req.AuthorId.HasValue)
            {
                author = await _authorRepo.GetByIdAsync(req.AuthorId.Value, ct);
                if (author is null)
                    throw new NotFoundException("Author", req.AuthorId.Value);
            }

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
                publishedYear: req.PublishedYear,
                externalAuthorName: req.ExternalAuthorName?.Trim()
            );

            await _bookRepo.AddAsync(book, ct);
            
            // Update author stats if author exists (handled in the same transaction)
            if (author != null)
            {
                author.IncrementBooksSubmitted();
            }

            // Single save changes for atomicity
            await _unitOfWork.SaveChangesAsync(ct);

            return new CreateBookResponse(book.Id);
        }
    }
}