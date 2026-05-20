using Application.Abstractions;
using Application.Book.Common;
using Application.Exceptions;
using Domain.Entities.Discount;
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
        private readonly IUnitOfWork _unitOfWork;

        public GetBookByIdHandler(IBookRepository repo,
            IDiscountRepository discountRepo,
            IBookCommentRepository commentRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
            _discountRepo = discountRepo;
            _commentRepo = commentRepo;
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
                await _unitOfWork.SaveChangesAsync(ct);
            }

            // Get active discount for this book (from standalone Discount entity)
            var activeDiscount = await _discountRepo.GetActiveDiscountForBookAsync(bookId, ct);

            BookDiscountInfo? discountInfo = null;
            decimal effectivePrice = book.Price;

            if (activeDiscount != null)
            {
                effectivePrice = activeDiscount.CalculateEffectivePrice(book.Price);
                discountInfo = new BookDiscountInfo(
                    activeDiscount.Id,
                    activeDiscount.Type.ToString(),
                    activeDiscount.Percentage,
                    activeDiscount.EndDate,
                    activeDiscount.RequiredTokenAmount
                );
            }

            var commentCount = await _commentRepo.GetTotalCountByBookIdAsync(bookId, ct);

            return new BookResponse(
                book.Id,
                book.Title,
                book.Description,
                book.AuthorId,
                book.Author?.User is not null ? $"{book.Author.User.FirstName} {book.Author.User.LastName}" : "Unknown",
                book.CategoryId,
                book.Category.Name,
                book.TotalPages,
                book.CoverImageUrl,
                null,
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
                effectivePrice,
                book.License,
                commentCount,
                discountInfo
            );
        }
    }
}