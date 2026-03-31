using Application.Abstractions;
using Application.Exceptions;
using Application.Review.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Review.GetMyBookReview
{
    public class GetMyBookReviewHandler
    {
        private readonly IBookReviewRepository _reviewRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public GetMyBookReviewHandler(IBookReviewRepository reviewRepo, IReaderProfileRepository readerRepo)
        {
            _reviewRepo = reviewRepo;
            _readerRepo = readerRepo;
        }

        public async Task<ReviewResponse?> Handle(GetMyBookReviewRequest request, CancellationToken ct)
        {
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null)
                throw new NotFoundException("Reader profile not found.");

            var review = await _reviewRepo.GetByReaderProfileAndBookAsync(reader.Id, request.BookId, ct);
            
            if (review == null) return null;

            var readerName = reader.User != null ? $"{reader.User.FirstName} {reader.User.LastName}" : "Unknown Reader";
            
            return new ReviewResponse(
                review.Id,
                review.BookId,
                review.ReaderProfileId,
                readerName,
                review.Rating,
                review.ReviewText,
                review.CreatedAt,
                review.UpdatedAt
            );
        }
    }
}
