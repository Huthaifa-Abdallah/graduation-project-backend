using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;
using Domain.Entities.PublisherRequest;

namespace Infrastructure.Repos
{
    public class PublisherRequestRepository : IPublisherRequestRepository
    {
        private readonly ApplicationDbContext _db;

        public PublisherRequestRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<PublisherRequestEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.PublisherRequests
                .Include(r => r.AuthorProfile)
                    .ThenInclude(ap => ap.User)
                .FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public Task<List<PublisherRequestEntity>> GetAllAsync(CancellationToken ct)
        {
            return _db.PublisherRequests
                .Include(r => r.AuthorProfile)
                    .ThenInclude(ap => ap.User)
           //     .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<int> CountPendingAsync(CancellationToken ct)
        {
            return _db.PublisherRequests
                .CountAsync(r => r.Status == Domain.Entities.PublisherRequest.PublisherRequestStatus.Pending, ct);
        }

        public Task<PublisherRequestEntity?> GetPendingByAuthorProfileIdAsync(int authorProfileId, CancellationToken ct)
        {
            return _db.PublisherRequests
                .FirstOrDefaultAsync(r => r.AuthorProfileId == authorProfileId &&
                                          r.Status == PublisherRequestStatus.Pending, ct);
        }

        public Task<List<PublisherRequestEntity>> GetByAuthorProfileIdAsync(int authorProfileId, CancellationToken ct)
        {
            return _db.PublisherRequests
                .Where(r => r.AuthorProfileId == authorProfileId)
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task AddAsync(PublisherRequestEntity request, CancellationToken ct)
        {
            await _db.PublisherRequests.AddAsync(request, ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
