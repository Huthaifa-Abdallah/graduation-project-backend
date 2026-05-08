using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.PublisherRequest;
using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;
using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.PublisherRequest.SubmitInquiry
{
    public class SubmitInquiryHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IPublisherRequestRepository _pubReqRepo;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitInquiryHandler(
            IUserRepository userRepo, 
            IPublisherRequestRepository pubReqRepo,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _pubReqRepo = pubReqRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, SubmitInquiryRequest request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
            {
                throw new NotFoundException("Author Profile not found.");
            }

            var entity = new PublisherRequestEntity(
                authorProfileId: user.AuthorProfile.Id,
                type: RequestType.GeneralInquiry,
                requestMessage: request.Message,
                targetBookId: null
            );

            await _pubReqRepo.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
