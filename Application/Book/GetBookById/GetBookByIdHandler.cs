using Application.Abstractions;
using Application.Book.Common;
using Application.Exceptions;
using Domain.Entities.Discount;
using Domain.Entities.UserEntity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.GetBookById
{
    public class GetBookByIdHandler
    {
        private readonly IBookRepository _repo;
        private readonly IDiscountRepository _discountRepo;
        private readonly IBookCommentRepository _commentRepo;
        private readonly IAppSettingRepository _settingRepo;
        private readonly IUserRepository _userRepo;
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IUnitOfWork _unitOfWork;

        public GetBookByIdHandler(IBookRepository repo,
            IDiscountRepository discountRepo,
            IBookCommentRepository commentRepo,
            IAppSettingRepository settingRepo,
            IUserRepository userRepo,
            IUserFavoriteBookRepository favRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
            _discountRepo = discountRepo;
            _commentRepo = commentRepo;
            _settingRepo = settingRepo;
            _userRepo = userRepo;
            _favRepo = favRepo;
        }

        public async Task<BookResponse> Handle(int bookId, bool incrementViewCount, bool includeUnpublished, int? currentUserId, CancellationToken ct)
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
                await _unitOfWork.SaveChangesAsync(ct);
            }

            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;
            var priceTokens = book.Price * tokensPerUSD;

            var commentCount = await _commentRepo.GetTotalCountByBookIdAsync(bookId, ct);
            var epubUrl = await GetEpubUrlForUserAsync(book, currentUserId, ct);

            Domain.Entities.UserFavoriteBook.ReadingStatus? libraryStatus = null;
            if (currentUserId.HasValue)
            {
                var user = await _userRepo.GetByIdWithProfilesAsync(currentUserId.Value, ct);
                if (user?.ReaderProfile != null)
                {
                    var fav = await _favRepo.GetAsync(user.ReaderProfile.Id, book.Id, ct);
                    if (fav != null)
                    {
                        libraryStatus = fav.Status;
                    }
                }
            }

            return new BookResponse(
                book.Id,
                book.Title,
                book.Description,
                book.AuthorId,
                book.AuthorId.HasValue && book.Author?.User is not null ? $"{book.Author.User.FirstName} {book.Author.User.LastName}" : (book.ExternalAuthorName ?? "Unknown"),
                book.CategoryId,
                book.Category.Name,
                book.TotalPages,
                book.CoverImageUrl,
                epubUrl,
                book.Isbn,
                book.LanguageId,
                book.Language?.Name,
                book.IsPublished,
                book.PublishedAt,
                book.PublishedYear,
                book.ViewCount,
                book.ReadCount,
                book.CreatedAt,
                book.Price,
                priceTokens,
                book.License,
                commentCount,
                book.AverageRating,
                book.RatingsCount,
                libraryStatus
            );
        }

        private async Task<string?> GetEpubUrlForUserAsync(Domain.Entities.Book.Book book, int? userId, CancellationToken ct)
        {
            // 1. If the book is free, anyone can read it
            if (book.Price == 0)
                return book.EpubFileUrl;

            // 2. If no user is authenticated, they cannot access the EPUB of a paid book
            if (!userId.HasValue)
                return null;

            // 3. Fetch user with profiles to determine their role
            var user = await _userRepo.GetByIdWithProfilesAsync(userId.Value, ct);
            if (user == null)
                return null;

            // 4. Admin has access to all books
            if (user.Role == UserRole.Admin)
                return book.EpubFileUrl;

            if (user.Role == UserRole.Author && user.AuthorProfile != null)
            {
                if (book.AuthorId.HasValue && user.AuthorProfile.Id == book.AuthorId.Value)
                    return book.EpubFileUrl;
            }

            // 6. Reader has access if they bought the book (exist in library)
            if (user.Role == UserRole.Reader && user.ReaderProfile != null)
            {
                var owned = await _favRepo.GetAsync(user.ReaderProfile.Id, book.Id, ct);
                if (owned != null)
                    return book.EpubFileUrl;
            }

            return null;
        }
    }
}