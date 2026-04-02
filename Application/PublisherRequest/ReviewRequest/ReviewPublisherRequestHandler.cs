using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Notification;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;
using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.PublisherRequest.ReviewRequest
{
    public class ReviewPublisherRequestHandler
    {
        private readonly IPublisherRequestRepository _repo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthorProfileRepository _authorRepo;
        private readonly INotificationRepository _notificationRepo;

        public ReviewPublisherRequestHandler(
            IPublisherRequestRepository repo,
            IAuthorProfileRepository authorRepo,
            INotificationRepository notificationRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
            _authorRepo = authorRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task Handle(int requestId, ReviewPublisherRequestRequest request, CancellationToken ct)
        {
            var publisherRequest = await _repo.GetByIdAsync(requestId, ct);

            if (publisherRequest is null)
                throw new NotFoundException("Publisher request", requestId);

            // Apply approve or reject via domain method
            if (request.IsApproved)
                publisherRequest.Approve(request.AdminId, request.AdminNotes);
            else
                publisherRequest.Reject(request.AdminId, request.AdminNotes);

            await _unitOfWork.SaveChangesAsync(ct);

            // Send notification to the author's user account
            var authorProfile = await _authorRepo.GetByIdAsync(publisherRequest.AuthorProfileId, ct);
            if (authorProfile is not null)
            {
                var notificationType = request.IsApproved
                    ? NotificationType.PublisherRequestApproved
                    : NotificationType.PublisherRequestRejected;

                var title = request.IsApproved ? "Publisher Request Approved! 🎉" : "Publisher Request Rejected";
                var message = request.IsApproved
                    ? "Congratulations! Your request to become a publisher has been approved."
                    : $"Your publisher request was rejected. {request.AdminNotes ?? ""}";

                var notification = new NotificationEntity(authorProfile.UserId, notificationType, title, message);
                await _notificationRepo.AddAsync(notification, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }
    }
}
