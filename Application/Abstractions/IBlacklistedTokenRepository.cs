using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IBlacklistedTokenRepository
    {
        Task AddAsync(BlacklistedToken token, CancellationToken ct = default);
        Task<bool> IsBlacklistedAsync(string token, CancellationToken ct = default);
    }
}
