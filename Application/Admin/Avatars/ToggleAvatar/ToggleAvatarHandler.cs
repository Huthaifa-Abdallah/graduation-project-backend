using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.Avatars.ToggleAvatar
{
    public class ToggleAvatarHandler
    {
        private readonly IAvatarRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public ToggleAvatarHandler(IAvatarRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int avatarId, ToggleAvatarRequest request, CancellationToken ct)
        {
            var avatar = await _repo.GetByIdAsync(avatarId, ct);
            if (avatar is null)
                throw new NotFoundException($"Avatar with ID {avatarId} was not found.");

            avatar.SetActive(request.IsActive);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
