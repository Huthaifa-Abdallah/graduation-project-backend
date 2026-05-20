using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Notification;
using Domain.Entities.PublisherRequest;
using System.Threading;
using System.Threading.Tasks;

using BookEntity = Domain.Entities.Book.Book;
using NotificationEntity = Domain.Entities.Notification.Notification;
using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.PublisherRequest.ReviewRequest
{
    public class ReviewPublisherRequestHandler
    {
        private readonly IPublisherRequestRepository _repo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationRepository _notificationRepo;
        private readonly IBookRepository _bookRepo;

        public ReviewPublisherRequestHandler(
            IPublisherRequestRepository repo,
            INotificationRepository notificationRepo,
            IBookRepository bookRepo,
            IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _notificationRepo = notificationRepo;
            _bookRepo = bookRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int requestId, ReviewPublisherRequestRequest request, CancellationToken ct)
        {
            var publisherRequest = await _repo.GetByIdAsync(requestId, ct);

            if (publisherRequest is null)
                throw new NotFoundException("Publisher request", requestId);

            // Enforce: once reviewed it cannot be changed
            if (publisherRequest.Status != PublisherRequestStatus.Pending)
                throw new ValidationException("This request has already been reviewed and cannot be changed.");

            if (request.IsApproved)
            {
                publisherRequest.Approve(request.AdminId, request.AdminNotes);

                // Auto-create and publish the book if this is a NewBook request
                if (publisherRequest.Type == RequestType.NewBook)
                {
                    var book = new BookEntity(
                        title: publisherRequest.BookTitle!,
                        isbn: publisherRequest.BookIsbn!,
                        authorId: publisherRequest.AuthorProfileId,
                        categoryId: publisherRequest.BookCategoryId!.Value,
                        totalPages: publisherRequest.BookTotalPages!.Value,
                        epubFileUrl: publisherRequest.BookEpubFileUrl!,
                        price: publisherRequest.BookPrice!.Value,
                        description: publisherRequest.BookSummary,
                        coverImageUrl: publisherRequest.BookCoverImageUrl
                    );
                    book.Publish();
                    await _bookRepo.AddAsync(book, ct);
                }
            }
            else
            {
                // AdminNotes is mandatory on rejection — enforced at domain level
                if (string.IsNullOrWhiteSpace(request.AdminNotes))
                    throw new ValidationException("Feedback is mandatory when rejecting a book request.");

                publisherRequest.Reject(request.AdminId, request.AdminNotes!);
            }

            await _unitOfWork.SaveChangesAsync(ct);

            // Send notification to the author
            if (publisherRequest.AuthorProfile?.UserId is int authorUserId)
            {
                var notificationType = request.IsApproved
                    ? NotificationType.PublisherRequestApproved
                    : NotificationType.PublisherRequestRejected;

                var title = request.IsApproved ? "Book Request Approved! 🎉" : "Book Request Rejected";
                var message = request.IsApproved
                    ? $"Your book \"{publisherRequest.BookTitle}\" has been approved and is now published!"
                    : $"Your book request was rejected. Feedback: {request.AdminNotes}";

                var notification = new NotificationEntity(authorUserId, notificationType, title, message);
                await _notificationRepo.AddAsync(notification, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }
    }
}
