using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Review.DeleteBookReview
{
    public class DeleteBookReviewHandler
    {
        private readonly IBookReviewRepository _reviewRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public DeleteBookReviewHandler(
            IBookReviewRepository reviewRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _reviewRepo = reviewRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
        }

        public async Task Handle(DeleteBookReviewRequest request, CancellationToken ct)
        {
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null)
                throw new NotFoundException("Reader profile not found.");

            var review = await _reviewRepo.GetByReaderProfileAndBookAsync(reader.Id, request.BookId, ct);
            if (review == null)
                throw new NotFoundException("Review not found.");

            var book = await _bookRepo.GetByIdWithDetailsAsync(request.BookId, ct);
            if (book != null)
            {
                book.RemoveRating(review.Rating);
            }

            await _reviewRepo.DeleteAsync(review, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
