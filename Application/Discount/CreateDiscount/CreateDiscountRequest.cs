using System;

namespace Application.Discount.CreateDiscount
{
    public record CreateDiscountRequest(
        int BookId,
        string DiscountType,     // "General" or "TokenBased"
        decimal Percentage,      // 1-99
        DateTime StartDate,
        DateTime EndDate,
        int? RequiredTokenAmount // Required only for TokenBased
    );
}
