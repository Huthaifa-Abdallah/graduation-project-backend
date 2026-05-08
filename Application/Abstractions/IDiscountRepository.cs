using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Discount;
using DiscountEntity = Domain.Entities.Discount.Discount;

namespace Application.Abstractions
{
    public interface IDiscountRepository
    {
        Task<DiscountEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<DiscountEntity?> GetByIdWithDetailsAsync(int id, CancellationToken ct);
        Task<DiscountEntity?> GetActiveDiscountForBookAsync(int bookId, CancellationToken ct);
        Task<bool> HasBlockingDiscountAsync(int bookId, CancellationToken ct);
        Task<List<DiscountEntity>> GetPendingAsync(CancellationToken ct);
        Task<List<DiscountEntity>> GetApprovedReadyToActivateAsync(CancellationToken ct);
        Task<List<DiscountEntity>> GetActiveExpiredAsync(CancellationToken ct);
        Task<List<DiscountEntity>> GetByAuthorProfileIdAsync(int authorProfileId, CancellationToken ct);
        Task AddAsync(DiscountEntity discount, CancellationToken ct);
        void Update(DiscountEntity discount);
    }
}
