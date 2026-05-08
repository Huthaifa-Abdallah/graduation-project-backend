using Application.Abstractions;
using Domain.Entities.Discount;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Discount.GetBookDiscount
{
    /// <summary>
    /// SRS Section 5.1: Returns the active discount for a book (if any), for display on the book detail page.
    /// </summary>
    public class GetBookDiscountHandler
    {
        private readonly IDiscountRepository _discountRepo;
        private readonly IDiscountUsageRepository _usageRepo;

        public GetBookDiscountHandler(IDiscountRepository discountRepo, IDiscountUsageRepository usageRepo)
        {
            _discountRepo = discountRepo;
            _usageRepo = usageRepo;
        }

        public async Task<BookDiscountDto?> Handle(int bookId, int? userId, CancellationToken ct)
        {
            var discount = await _discountRepo.GetActiveDiscountForBookAsync(bookId, ct);
            if (discount == null)
                return null;

            bool? hasUserUsedDiscount = null;
            if (userId.HasValue && discount.Type == DiscountType.TokenBasedDiscount)
            {
                hasUserUsedDiscount = await _usageRepo.HasCompletedUsageAsync(discount.Id, userId.Value, ct);
            }

            return new BookDiscountDto(
                DiscountId: discount.Id,
                DiscountType: discount.Type.ToString(),
                Percentage: discount.Percentage,
                StartDate: discount.StartDate,
                EndDate: discount.EndDate,
                RequiredTokenAmount: discount.RequiredTokenAmount,
                HasUserAlreadyUsed: hasUserUsedDiscount
            );
        }
    }

    public record BookDiscountDto(
        int DiscountId,
        string DiscountType,
        decimal Percentage,
        System.DateTime StartDate,
        System.DateTime EndDate,
        int? RequiredTokenAmount,
        bool? HasUserAlreadyUsed    // null if not logged in or general discount
    );
}
