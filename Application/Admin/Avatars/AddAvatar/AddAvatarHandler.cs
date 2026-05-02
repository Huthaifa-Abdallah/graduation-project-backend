using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;
using AvatarEntity = Domain.Entities.Avatar.Avatar;

namespace Application.Admin.Avatars.AddAvatar
{
    public class AddAvatarHandler
    {
        private readonly IAvatarRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public AddAvatarHandler(IAvatarRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(AddAvatarRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ValidationException("Avatar name is required.");

            if (string.IsNullOrWhiteSpace(request.ImageUrl))
                throw new ValidationException("Avatar image URL is required.");

            var avatar = new AvatarEntity(request.Name, request.ImageUrl);

            await _repo.AddAsync(avatar, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
