using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.UpdateBook
{
    public class UpdateBookHandler
    {
        private readonly IBookRepository _bookRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ILanguageRepository _languageRepo;
        private readonly IAuthorProfileRepository _authorRepo;

        public UpdateBookHandler(
            IBookRepository bookRepo,
            ICategoryRepository categoryRepo,
            ILanguageRepository languageRepo,
            IAuthorProfileRepository authorRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _languageRepo = languageRepo;
            _authorRepo = authorRepo;
        }

        public async Task Handle(int bookId, UpdateBookRequest req, CancellationToken ct)
        {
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

            var book = await _bookRepo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new NotFoundException(nameof(book), bookId);

            // Check if new author exists (if provided)
            Domain.Entities.AuthorProfile.AuthorProfile? newAuthor = null;
            if (req.AuthorId.HasValue)
            {
                newAuthor = await _authorRepo.GetByIdAsync(req.AuthorId.Value, ct);
                if (newAuthor is null)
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
            var exists = await _bookRepo.TitleExistsAsync(title, excludeBookId: bookId, ct);
            if (exists)
                throw new ConflictException("Book title already exists.");

            // Handle author change and stats transfer
            if (book.AuthorId != req.AuthorId)
            {
                if (book.AuthorId.HasValue)
                {
                    var oldAuthor = await _authorRepo.GetByIdAsync(book.AuthorId.Value, ct);
                    if (oldAuthor != null)
                    {
                        oldAuthor.DecrementBooksSubmitted();
                        if (book.IsPublished)
                            oldAuthor.DecrementBooksPublished();
                    }
                }

                if (newAuthor != null)
                {
                    newAuthor.IncrementBooksSubmitted();
                    if (book.IsPublished)
                        newAuthor.IncrementBooksPublished();
                }
            }

            book.UpdateInfo(
                title: title,
                isbn: req.Isbn.Trim(),
                description: req.Description?.Trim(),
                categoryId: req.CategoryId,
                totalPages: req.TotalPages,
                coverImageUrl: req.CoverImageUrl?.Trim(),
                languageId: req.LanguageId,
                publishedYear: req.PublishedYear,
                price: req.Price,
                license: req.License?.Trim(),
                authorId: req.AuthorId,
                epubFileUrl: req.EpubFileUrl.Trim(),
                externalAuthorName: req.ExternalAuthorName?.Trim()
            );

            _bookRepo.Update(book);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}