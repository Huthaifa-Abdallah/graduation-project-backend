using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.PublisherRequest.GetMyRequests
{
    public class GetMyRequestsHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IPublisherRequestRepository _pubReqRepo;

        public GetMyRequestsHandler(IUserRepository userRepo, IPublisherRequestRepository pubReqRepo)
        {
            _userRepo = userRepo;
            _pubReqRepo = pubReqRepo;
        }

        public async Task<List<MyPublisherRequestDto>> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
                throw new NotFoundException("Author Profile not found.");

            var requests = await _pubReqRepo.GetByAuthorProfileIdAsync(user.AuthorProfile.Id, ct);

            return requests.Select(r => new MyPublisherRequestDto(
                r.Id,
                r.Type.ToString(),
                r.TargetBookId,
                r.RequestMessage,
                r.Status.ToString(),
                r.AdminNotes,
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
