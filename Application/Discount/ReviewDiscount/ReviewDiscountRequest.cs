namespace Application.Discount.ReviewDiscount
{
    public record ReviewDiscountRequest(
        int AdminId,
        bool IsApproved,
        string? AdminNotes
    );
}
