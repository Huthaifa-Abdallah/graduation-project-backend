using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.Discount;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class DiscountUsageRepository : IDiscountUsageRepository
    {
        private readonly ApplicationDbContext _db;

        public DiscountUsageRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<DiscountUsage?> GetActiveUsageAsync(int discountId, int userId, CancellationToken ct)
        {
            // Active usage = applied but not completed and not refunded
            return _db.DiscountUsages
                .FirstOrDefaultAsync(u => u.DiscountId == discountId
                    && u.UserId == userId
                    && !u.IsCompleted
                    && u.RefundedAt == null, ct);
        }

        public Task<bool> HasCompletedUsageAsync(int discountId, int userId, CancellationToken ct)
        {
            return _db.DiscountUsages
                .AnyAsync(u => u.DiscountId == discountId
                    && u.UserId == userId
                    && u.IsCompleted, ct);
        }

        public async Task AddAsync(DiscountUsage usage, CancellationToken ct)
        {
            await _db.DiscountUsages.AddAsync(usage, ct);
        }

        public void Update(DiscountUsage usage)
        {
            _db.DiscountUsages.Update(usage);
        }
    }
}
