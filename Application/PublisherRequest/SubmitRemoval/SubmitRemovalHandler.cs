using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.PublisherRequest;
using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;
using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.PublisherRequest.SubmitRemoval
{
    public class SubmitRemovalHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IPublisherRequestRepository _pubReqRepo;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitRemovalHandler(
            IUserRepository userRepo, 
            IBookRepository bookRepo, 
            IPublisherRequestRepository pubReqRepo,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
            _pubReqRepo = pubReqRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, SubmitRemovalRequest request, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
            {
                throw new NotFoundException("Author Profile not found.");
            }

            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book == null || book.AuthorId != user.AuthorProfile.Id)
            {
                throw new NotFoundException("Book not found or does not belong to you.");
            }

            var entity = new PublisherRequestEntity(
                authorProfileId: user.AuthorProfile.Id,
                type: RequestType.RemoveBook,
                requestMessage: request.Reason,
                targetBookId: book.Id
            );

            await _pubReqRepo.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
