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

        public UpdateBookHandler(
            IBookRepository bookRepo,
            ICategoryRepository categoryRepo,
            ILanguageRepository languageRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _languageRepo = languageRepo;
        }

        public async Task Handle(int bookId, UpdateBookRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                throw new ValidationException("Book title is required.");

            if (string.IsNullOrWhiteSpace(req.Isbn))
                throw new ValidationException("ISBN is required.");

            if (req.TotalPages <= 0)
                throw new ValidationException("Total pages must be positive.");

            var book = await _bookRepo.GetByIdAsync(bookId, ct);
            if (book is null)
                throw new NotFoundException(nameof(book), bookId);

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
                license: req.License?.Trim()
            );

            _bookRepo.Update(book);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}