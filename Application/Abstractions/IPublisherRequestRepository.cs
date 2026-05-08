using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.Abstractions
{
    public interface IPublisherRequestRepository
    {
        Task<PublisherRequestEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<List<PublisherRequestEntity>> GetAllAsync(CancellationToken ct);
        Task<int> CountPendingAsync(CancellationToken ct);
        Task<PublisherRequestEntity?> GetPendingByAuthorProfileIdAsync(int authorProfileId, CancellationToken ct);
        Task<List<PublisherRequestEntity>> GetByAuthorProfileIdAsync(int authorProfileId, CancellationToken ct);
        Task AddAsync(PublisherRequestEntity request, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
