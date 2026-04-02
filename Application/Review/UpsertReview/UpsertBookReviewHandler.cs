using Application.Abstractions;
using Application.Exceptions;
using Application.Review.Common;
using Domain.Entities.BookReview;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Review.UpsertReview
{
    public class UpsertBookReviewHandler
    {
        private readonly IBookReviewRepository _reviewRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IReadingSessionRepository _sessionRepo;

        public UpsertBookReviewHandler(
            IBookReviewRepository reviewRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IReadingSessionRepository sessionRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _reviewRepo = reviewRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
            _sessionRepo = sessionRepo;
        }

        public async Task<ReviewResponse> Handle(UpsertBookReviewRequest request, CancellationToken ct)
        {
            // 1. Get ReaderProfile
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Validate book exists and is published
            var book = await _bookRepo.GetByIdWithDetailsAsync(request.BookId, ct);
            if (book == null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            // 3. User must have a completed ReadingSession for this book
            var session = await _sessionRepo.GetByReaderProfileAndBookAsync(reader.Id, request.BookId, ct);
            if (session == null || !session.IsCompleted)
                throw new ForbiddenAccessException("You must complete reading the book before leaving a review.");

            // 4. Upsert Logic
            var existingReview = await _reviewRepo.GetByReaderProfileAndBookAsync(reader.Id, request.BookId, ct);
            
            BookReview review;

            if (existingReview != null)
            {
                // Update
                var oldRating = existingReview.Rating;
                existingReview.UpdateReview(request.Rating, request.ReviewText);
                
                // Update Book Rating Stats
                book.UpdateRating(oldRating, request.Rating);
                await _reviewRepo.UpdateAsync(existingReview, ct);
                review = existingReview;
            }
            else
            {
                // Insert
                review = new BookReview(reader.Id, request.BookId, request.Rating, request.ReviewText);
                
                // Update Book Rating Stats
                book.AddRating(request.Rating);
                await _reviewRepo.AddAsync(review, ct);
            }

            // Save all changes (updates book and review via shared DbContext)
            await _unitOfWork.SaveChangesAsync(ct);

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
