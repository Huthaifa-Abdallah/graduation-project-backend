using Application.Abstractions;
using Application.Exceptions;
using Application.PublisherRequest.Common;
using System.Threading;
using System.Threading.Tasks;

using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.PublisherRequest.SubmitRequest
{
    public class SubmitPublisherRequestHandler
    {
        private readonly IPublisherRequestRepository _repo;

        public SubmitPublisherRequestHandler(IPublisherRequestRepository repo)
        {
            _repo = repo;
        }

        public async Task<PublisherRequestResponse> Handle(SubmitPublisherRequestRequest request, CancellationToken ct)
        {
            // Prevent duplicate pending requests
            var existing = await _repo.GetPendingByAuthorProfileIdAsync(request.AuthorProfileId, ct);
            if (existing is not null)
                throw new ConflictException("You already have a pending publisher request.");

            var entity = new PublisherRequestEntity(request.AuthorProfileId, request.RequestMessage);

            await _repo.AddAsync(entity, ct);
            await _repo.SaveChangesAsync(ct);

            return new PublisherRequestResponse(
                entity.Id,
                entity.AuthorProfileId,
                entity.RequestMessage,
                entity.Status,
                entity.AdminNotes,
                entity.ReviewedByAdminId,
                entity.CreatedAt,
                entity.ReviewedAt
            );
        }
    }
}
