using Domain.Entities.BookPurchase;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IBookPurchaseRepository
    {
        Task AddAsync(BookPurchase purchase, CancellationToken ct);
        Task<(int USDCount, int TokenCount)> GetSalesCountAsync(CancellationToken ct);
        Task<(decimal USDRevenue, int TokensRevenue)> GetTotalRevenueAsync(CancellationToken ct);
    }
}
