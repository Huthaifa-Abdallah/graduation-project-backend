using System;

namespace Application.Discount.Common
{
    public record DiscountDto(
        int Id,
        int BookId,
        string BookTitle,
        string AuthorName,
        string DiscountType,        // "GeneralDiscount" or "TokenBasedDiscount"
        decimal Percentage,
        DateTime StartDate,
        DateTime EndDate,
        int? RequiredTokenAmount,
        string Status,              // "Pending", "Approved", "Active", "Expired", "Rejected"
        string? AdminNotes,
        DateTime CreatedAt,
        DateTime? ReviewedAt
    );
}
