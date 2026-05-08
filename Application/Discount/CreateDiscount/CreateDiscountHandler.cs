using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Discount;
using Domain.Entities.Notification;
using Domain.Entities.UserEntity;
using System;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Discount.CreateDiscount
{
    public class CreateDiscountHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IDiscountRepository _discountRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDiscountHandler(
            IUserRepository userRepo,
            IBookRepository bookRepo,
            IDiscountRepository discountRepo,
            INotificationRepository notificationRepo,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _discountRepo = discountRepo;
            _notificationRepo = notificationRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, CreateDiscountRequest req, CancellationToken ct)
        {
            // 1. Validate author
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
                throw new NotFoundException("Author Profile not found.");

            // 2. Validate book ownership
            var book = await _bookRepo.GetByIdWithDetailsAsync(req.BookId, ct);
            if (book == null || book.AuthorId != user.AuthorProfile.Id)
                throw new NotFoundException("Book not found or you do not have permission.");

            // 3. BR-01: Only one discount per book at a time (except Rejected/Expired)
            var hasBlocking = await _discountRepo.HasBlockingDiscountAsync(req.BookId, ct);
            if (hasBlocking)
                throw new InvalidOperationException("This book already has an active or pending discount. Wait for it to expire or be rejected before creating a new one.");

            // 4. Parse discount type
            if (!Enum.TryParse<DiscountType>(req.DiscountType == "General" ? "GeneralDiscount" : "TokenBasedDiscount", out var discountType))
                throw new ArgumentException("Invalid discount type. Must be 'General' or 'TokenBased'.");

            // 5. Create discount (domain validates all fields)
            var discount = new Domain.Entities.Discount.Discount(
                bookId: req.BookId,
                authorProfileId: user.AuthorProfile.Id,
                type: discountType,
                percentage: req.Percentage,
                startDate: req.StartDate,
                endDate: req.EndDate,
                requiredTokenAmount: req.RequiredTokenAmount
            );

            await _discountRepo.AddAsync(discount, ct);

            // 6. SRS Section 8: Notify admin about new discount pending review
            // (In a real system, admin notification would go to all admins.
            //  Here we save a record; the admin dashboard queries pending discounts.)

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
