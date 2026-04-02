using Application.Abstractions;
using Application.Exceptions;
using Application.Review.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Review.GetBookReviews
{
    public record PagedReviewResponse(
        IEnumerable<ReviewResponse> Reviews,
        int TotalCount,
        int PageNumber,
        int PageSize
    );

    public class GetBookReviewsHandler
    {
        private readonly IBookReviewRepository _reviewRepo;
        private readonly IBookRepository _bookRepo;

        public GetBookReviewsHandler(IBookReviewRepository reviewRepo, IBookRepository bookRepo)
        {
            _reviewRepo = reviewRepo;
            _bookRepo = bookRepo;
        }

        public async Task<PagedReviewResponse> Handle(GetBookReviewsRequest request, CancellationToken ct)
        {
            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book == null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            var reviews = await _reviewRepo.GetByBookIdAsync(request.BookId, request.PageNumber, request.PageSize, ct);
            var totalCount = await _reviewRepo.GetTotalCountByBookIdAsync(request.BookId, ct);

            var mappedReviews = reviews.Select(r => new ReviewResponse(
                r.Id,
                r.BookId,
                r.ReaderProfileId,
                r.ReaderProfile?.User != null ? $"{r.ReaderProfile.User.FirstName} {r.ReaderProfile.User.LastName}" : "Unknown Reader",
                r.Rating,
                r.ReviewText,
                r.CreatedAt,
                r.UpdatedAt
            ));

            return new PagedReviewResponse(mappedReviews, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
