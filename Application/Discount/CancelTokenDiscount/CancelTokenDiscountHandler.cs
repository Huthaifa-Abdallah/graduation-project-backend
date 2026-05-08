using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Discount;
using Domain.Entities.Notification;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Discount.CancelTokenDiscount
{
    /// <summary>
    /// SRS Section 5.4: Token refund when user exits checkout without completing purchase.
    /// Implements BR-06 (full token refund on cancel).
    /// </summary>
    public class CancelTokenDiscountHandler
    {
        private readonly IDiscountUsageRepository _usageRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly ITokenTransactionRepository _tokenTxRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CancelTokenDiscountHandler(
            IDiscountUsageRepository usageRepo,
            IReaderProfileRepository readerRepo,
            ITokenTransactionRepository tokenTxRepo,
            INotificationRepository notificationRepo,
            IUnitOfWork unitOfWork)
        {
            _usageRepo = usageRepo;
            _readerRepo = readerRepo;
            _tokenTxRepo = tokenTxRepo;
            _notificationRepo = notificationRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, int discountId, CancellationToken ct)
        {
            // 1. Find the active (non-completed, non-refunded) usage
            var usage = await _usageRepo.GetActiveUsageAsync(discountId, userId, ct);
            if (usage == null)
                throw new NotFoundException("No active discount usage found to cancel.");

            // 2. Mark usage as refunded
            usage.MarkRefunded();
            _usageRepo.Update(usage);

            // 3. Refund tokens to reader's wallet
            var readerProfile = await _readerRepo.GetByUserIdAsync(userId, ct);
            if (readerProfile == null)
                throw new NotFoundException("Reader profile not found.");

            readerProfile.AddTokens(usage.TokensSpent);

            // 4. SRS Section 9.3: Log the refund transaction
            var tokenTx = new TokenTransaction(userId, usage.TokensSpent, TokenTransactionType.Refunded, discountId);
            await _tokenTxRepo.AddAsync(tokenTx, ct);

            // 5. SRS Section 8: Notify user about token refund
            var notification = new NotificationEntity(
                userId,
                NotificationType.TokensRefunded,
                "Tokens Refunded",
                $"{usage.TokensSpent} tokens have been refunded to your wallet because the purchase was not completed."
            );
            await _notificationRepo.AddAsync(notification, ct);

            // 6. Atomically save (SRS Section 9.1)
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
