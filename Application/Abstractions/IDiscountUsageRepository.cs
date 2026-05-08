using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Discount;

namespace Application.Abstractions
{
    public interface IDiscountUsageRepository
    {
        Task<DiscountUsage?> GetActiveUsageAsync(int discountId, int userId, CancellationToken ct);
        Task<bool> HasCompletedUsageAsync(int discountId, int userId, CancellationToken ct);
        Task AddAsync(DiscountUsage usage, CancellationToken ct);
        void Update(DiscountUsage usage);
    }
}
