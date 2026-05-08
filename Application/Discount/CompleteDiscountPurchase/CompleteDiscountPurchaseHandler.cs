using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Discount.CompleteDiscountPurchase
{
    /// <summary>
    /// SRS Section 5.3 (step 5): User completes purchase with token-based discount applied.
    /// Marks the discount usage as completed. Tokens are NOT refunded after this.
    /// Implements BR-07 (one-time use — records the user-discount pair as used).
    /// </summary>
    public class CompleteDiscountPurchaseHandler
    {
        private readonly IDiscountUsageRepository _usageRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CompleteDiscountPurchaseHandler(
            IDiscountUsageRepository usageRepo,
            IUnitOfWork unitOfWork)
        {
            _usageRepo = usageRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, int discountId, CancellationToken ct)
        {
            var usage = await _usageRepo.GetActiveUsageAsync(discountId, userId, ct);
            if (usage == null)
                throw new NotFoundException("No active discount usage found to complete.");

            usage.MarkCompleted();
            _usageRepo.Update(usage);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
