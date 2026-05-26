using Application.Abstractions;
using Domain.Entities.BookPurchase;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class BookPurchaseRepository : IBookPurchaseRepository
    {
        private readonly ApplicationDbContext _db;

        public BookPurchaseRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(BookPurchase purchase, CancellationToken ct)
        {
            await _db.BookPurchases.AddAsync(purchase, ct);
        }

        public async Task<(int USDCount, int TokenCount)> GetSalesCountAsync(CancellationToken ct)
        {
            var usdCount = await _db.BookPurchases.CountAsync(bp => bp.PurchaseType == PurchaseType.USD, ct);
            var tokenCount = await _db.BookPurchases.CountAsync(bp => bp.PurchaseType == PurchaseType.Tokens, ct);

            return (usdCount, tokenCount);
        }

        public async Task<(decimal USDRevenue, int TokensRevenue)> GetTotalRevenueAsync(CancellationToken ct)
        {
            var usdRevenue = await _db.BookPurchases
                .Where(bp => bp.PurchaseType == PurchaseType.USD)
                .SumAsync(bp => bp.Price, ct);

            var tokensRevenue = await _db.BookPurchases
                .Where(bp => bp.PurchaseType == PurchaseType.Tokens)
                .SumAsync(bp => bp.TokensSpent, ct);

            return (usdRevenue, tokensRevenue);
        }
    }
}
