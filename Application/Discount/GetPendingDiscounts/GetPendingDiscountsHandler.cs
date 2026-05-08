using Application.Abstractions;
using Application.Discount.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Discount.GetPendingDiscounts
{
    public class GetPendingDiscountsHandler
    {
        private readonly IDiscountRepository _discountRepo;

        public GetPendingDiscountsHandler(IDiscountRepository discountRepo)
        {
            _discountRepo = discountRepo;
        }

        public async Task<List<DiscountDto>> Handle(CancellationToken ct)
        {
            var discounts = await _discountRepo.GetPendingAsync(ct);

            return discounts.Select(d => new DiscountDto(
                d.Id,
                d.BookId,
                d.Book?.Title ?? "Unknown",
                d.AuthorProfile?.User != null
                    ? $"{d.AuthorProfile.User.FirstName} {d.AuthorProfile.User.LastName}"
                    : "Unknown",
                d.Type.ToString(),
                d.Percentage,
                d.StartDate,
                d.EndDate,
                d.RequiredTokenAmount,
                d.Status.ToString(),
                d.AdminNotes,
                d.CreatedAt,
                d.ReviewedAt
            )).ToList();
        }
    }
}
