using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Discount;

namespace Application.Abstractions
{
    public interface ITokenTransactionRepository
    {
        Task AddAsync(TokenTransaction transaction, CancellationToken ct);
    }
}
