using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Notification;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Discount.ReviewDiscount
{
    public class ReviewDiscountHandler
    {
        private readonly IDiscountRepository _discountRepo;
        private readonly IAuthorProfileRepository _authorRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IUnitOfWork _unitOfWork;

        public ReviewDiscountHandler(
            IDiscountRepository discountRepo,
            IAuthorProfileRepository authorRepo,
            INotificationRepository notificationRepo,
            IUnitOfWork unitOfWork)
        {
            _discountRepo = discountRepo;
            _authorRepo = authorRepo;
            _notificationRepo = notificationRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int discountId, ReviewDiscountRequest request, CancellationToken ct)
        {
            var discount = await _discountRepo.GetByIdWithDetailsAsync(discountId, ct);
            if (discount == null)
                throw new NotFoundException("Discount", discountId);

            if (request.IsApproved)
            {
                discount.Approve(request.AdminId, request.AdminNotes);
            }
            else
            {
                // BR-04: Rejected discount frees the book's discount slot
                discount.Reject(request.AdminId, request.AdminNotes);
            }

            _discountRepo.Update(discount);

            // SRS Section 8: Notify author
            var authorProfile = await _authorRepo.GetByIdAsync(discount.AuthorProfileId, ct);
            if (authorProfile != null)
            {
                var bookTitle = discount.Book?.Title ?? "your book";

                if (request.IsApproved)
                {
                    var notification = new NotificationEntity(
                        authorProfile.UserId,
                        NotificationType.DiscountApproved,
                        "Discount Approved! 🎉",
                        $"Your discount for '{bookTitle}' has been approved and will go live on {discount.StartDate:yyyy-MM-dd}."
                    );
                    await _notificationRepo.AddAsync(notification, ct);
                }
                else
                {
                    var notification = new NotificationEntity(
                        authorProfile.UserId,
                        NotificationType.DiscountRejected,
                        "Discount Not Approved",
                        $"Your discount for '{bookTitle}' was not approved. You may create a new discount. {request.AdminNotes ?? ""}"
                    );
                    await _notificationRepo.AddAsync(notification, ct);
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
