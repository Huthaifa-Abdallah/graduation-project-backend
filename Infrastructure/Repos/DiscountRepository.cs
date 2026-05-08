using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.Discount;
using DiscountEntity = Domain.Entities.Discount.Discount;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class DiscountRepository : IDiscountRepository
    {
        private readonly ApplicationDbContext _db;

        public DiscountRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<DiscountEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.Discounts
                .FirstOrDefaultAsync(d => d.Id == id, ct);
        }

        public Task<DiscountEntity?> GetByIdWithDetailsAsync(int id, CancellationToken ct)
        {
            return _db.Discounts
                .Include(d => d.Book)
                    .ThenInclude(b => b.Author)
                        .ThenInclude(a => a.User)
                .Include(d => d.Usages)
                .FirstOrDefaultAsync(d => d.Id == id, ct);
        }

        public Task<DiscountEntity?> GetActiveDiscountForBookAsync(int bookId, CancellationToken ct)
        {
            return _db.Discounts
                .FirstOrDefaultAsync(d => d.BookId == bookId && d.Status == DiscountStatus.Active, ct);
        }

        public Task<bool> HasBlockingDiscountAsync(int bookId, CancellationToken ct)
        {
            // BR-01: Only one discount per book at a time (except Rejected and Expired)
            return _db.Discounts
                .AnyAsync(d => d.BookId == bookId
                    && d.Status != DiscountStatus.Rejected
                    && d.Status != DiscountStatus.Expired, ct);
        }

        public Task<List<DiscountEntity>> GetPendingAsync(CancellationToken ct)
        {
            return _db.Discounts
                .Include(d => d.Book)
                .Include(d => d.AuthorProfile)
                    .ThenInclude(a => a.User)
                .Where(d => d.Status == DiscountStatus.Pending)
                .OrderBy(d => d.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<DiscountEntity>> GetApprovedReadyToActivateAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            return _db.Discounts
                .Where(d => d.Status == DiscountStatus.Approved && d.StartDate <= now)
                .ToListAsync(ct);
        }

        public Task<List<DiscountEntity>> GetActiveExpiredAsync(CancellationToken ct)
        {
            var now = DateTime.UtcNow;
            return _db.Discounts
                .Include(d => d.Book)
                    .ThenInclude(b => b.Author)
                        .ThenInclude(a => a.User)
                .Where(d => d.Status == DiscountStatus.Active && d.EndDate < now)
                .ToListAsync(ct);
        }

        public Task<List<DiscountEntity>> GetByAuthorProfileIdAsync(int authorProfileId, CancellationToken ct)
        {
            return _db.Discounts
                .Include(d => d.Book)
                .Where(d => d.AuthorProfileId == authorProfileId)
                .OrderByDescending(d => d.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task AddAsync(DiscountEntity discount, CancellationToken ct)
        {
            await _db.Discounts.AddAsync(discount, ct);
        }

        public void Update(DiscountEntity discount)
        {
            _db.Discounts.Update(discount);
        }
    }
}
