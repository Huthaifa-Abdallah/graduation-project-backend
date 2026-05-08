using Application.Abstractions;
using Application.Discount.Common;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Discount.GetMyDiscounts
{
    public class GetMyDiscountsHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IDiscountRepository _discountRepo;

        public GetMyDiscountsHandler(IUserRepository userRepo, IDiscountRepository discountRepo)
        {
            _userRepo = userRepo;
            _discountRepo = discountRepo;
        }

        public async Task<List<DiscountDto>> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
                throw new NotFoundException("Author Profile not found.");

            var discounts = await _discountRepo.GetByAuthorProfileIdAsync(user.AuthorProfile.Id, ct);

            return discounts.Select(d => new DiscountDto(
                d.Id,
                d.BookId,
                d.Book?.Title ?? "Unknown",
                $"{user.FirstName} {user.LastName}",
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
