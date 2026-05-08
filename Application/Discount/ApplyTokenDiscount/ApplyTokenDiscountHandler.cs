using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Discount;
using Domain.Entities.Notification;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Discount.ApplyTokenDiscount
{
    /// <summary>
    /// SRS Section 5.3: User applies a token-based discount at checkout.
    /// Implements BR-05 (tokens deducted at apply time), BR-07 (one-time use),
    /// BR-08 (insufficient token guard).
    /// </summary>
    public class ApplyTokenDiscountHandler
    {
        private readonly IDiscountRepository _discountRepo;
        private readonly IDiscountUsageRepository _usageRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly ITokenTransactionRepository _tokenTxRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IUnitOfWork _unitOfWork;

        public ApplyTokenDiscountHandler(
            IDiscountRepository discountRepo,
            IDiscountUsageRepository usageRepo,
            IReaderProfileRepository readerRepo,
            ITokenTransactionRepository tokenTxRepo,
            INotificationRepository notificationRepo,
            IUnitOfWork unitOfWork)
        {
            _discountRepo = discountRepo;
            _usageRepo = usageRepo;
            _readerRepo = readerRepo;
            _tokenTxRepo = tokenTxRepo;
            _notificationRepo = notificationRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApplyTokenDiscountResponse> Handle(int userId, int discountId, CancellationToken ct)
        {
            // 1. Validate discount exists and is Active
            var discount = await _discountRepo.GetByIdWithDetailsAsync(discountId, ct);
            if (discount == null)
                throw new NotFoundException("Discount", discountId);

            if (discount.Status != DiscountStatus.Active)
                throw new InvalidOperationException("This discount is not currently active.");

            if (discount.Type != DiscountType.TokenBasedDiscount)
                throw new InvalidOperationException("This is a general discount and does not require token application.");

            // 2. BR-07: One-time use enforcement
            var hasUsed = await _usageRepo.HasCompletedUsageAsync(discountId, userId, ct);
            if (hasUsed)
                throw new InvalidOperationException("You have already used this discount.");

            // Check for existing active (non-completed, non-refunded) usage
            var existingUsage = await _usageRepo.GetActiveUsageAsync(discountId, userId, ct);
            if (existingUsage != null)
                throw new InvalidOperationException("You have already applied this discount. Complete checkout or cancel first.");

            // 3. BR-08: Check token balance
            var readerProfile = await _readerRepo.GetByUserIdAsync(userId, ct);
            if (readerProfile == null)
                throw new NotFoundException("Reader profile not found.");

            var requiredTokens = discount.RequiredTokenAmount!.Value;
            if (readerProfile.TokenBalance < requiredTokens)
                throw new InvalidOperationException($"Insufficient tokens. You need {requiredTokens} tokens but have {readerProfile.TokenBalance}.");

            // 4. BR-05: Deduct tokens immediately
            readerProfile.SpendTokens(requiredTokens);

            // 5. Create usage record
            var usage = new DiscountUsage(discountId, userId, requiredTokens);
            await _usageRepo.AddAsync(usage, ct);

            // 6. SRS Section 9.3: Log token transaction
            var tokenTx = new TokenTransaction(userId, requiredTokens, TokenTransactionType.Deducted, discountId);
            await _tokenTxRepo.AddAsync(tokenTx, ct);

            // 7. SRS Section 8: Notify user about token deduction
            var notification = new NotificationEntity(
                userId,
                NotificationType.TokensDeducted,
                "Tokens Deducted",
                $"{requiredTokens} tokens have been deducted from your wallet to apply the discount."
            );
            await _notificationRepo.AddAsync(notification, ct);

            // 8. Atomically save everything (SRS Section 9.1)
            await _unitOfWork.SaveChangesAsync(ct);

            var effectivePrice = discount.CalculateEffectivePrice(discount.Book.Price);
            return new ApplyTokenDiscountResponse(
                DiscountId: discountId,
                OriginalPrice: discount.Book.Price,
                DiscountedPrice: effectivePrice,
                TokensSpent: requiredTokens,
                RemainingTokenBalance: readerProfile.TokenBalance
            );
        }
    }

    public record ApplyTokenDiscountResponse(
        int DiscountId,
        decimal OriginalPrice,
        decimal DiscountedPrice,
        int TokensSpent,
        int RemainingTokenBalance
    );
}
