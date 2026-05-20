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
                r.AuthorProfile?.User is not null
                    ? $"{r.AuthorProfile.User.FirstName} {r.AuthorProfile.User.LastName}"
                    : "Unknown",
                r.Type.ToString(),
                r.RequestMessage,
                r.Status,
                r.AdminNotes,
                r.ReviewedByAdminId,
                r.CreatedAt,
                r.ReviewedAt,
                r.BookTitle,
                r.BookEpubFileUrl,
                r.BookCoverImageUrl,
                r.BookIsbn,
                r.BookSummary,
                r.BookCategoryId,
                r.BookLanguageId,
                r.BookPrice,
                r.BookTotalPages
            )).ToList();
        }
    }
}
