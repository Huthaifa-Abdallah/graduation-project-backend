using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using AvatarEntity = Domain.Entities.Avatar.Avatar;

namespace Application.Abstractions
{
    public interface IAvatarRepository
    {
        Task<List<AvatarEntity>> GetAllAsync(CancellationToken ct);
        Task<List<AvatarEntity>> GetActiveAsync(CancellationToken ct);
        Task<AvatarEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(AvatarEntity avatar, CancellationToken ct);
        void Remove(AvatarEntity avatar);
    }
}
