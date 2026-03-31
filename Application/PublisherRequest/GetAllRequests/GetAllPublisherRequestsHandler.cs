using Application.Abstractions;
using Application.PublisherRequest.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.PublisherRequest.GetAllRequests
{
    public class GetAllPublisherRequestsHandler
    {
        private readonly IPublisherRequestRepository _repo;

        public GetAllPublisherRequestsHandler(IPublisherRequestRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<PublisherRequestResponse>> Handle(CancellationToken ct)
        {
            var requests = await _repo.GetAllAsync(ct);

            return requests.Select(r => new PublisherRequestResponse(
                r.Id,
                r.AuthorProfileId,
                r.RequestMessage,
                r.Status,
                r.AdminNotes,
                r.ReviewedByAdminId,
                r.CreatedAt,
                r.ReviewedAt
            )).ToList();
        }
    }
}
