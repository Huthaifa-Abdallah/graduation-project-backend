using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.Avatars.DeleteAvatar
{
    public class DeleteAvatarHandler
    {
        private readonly IAvatarRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteAvatarHandler(IAvatarRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int avatarId, CancellationToken ct)
        {
            var avatar = await _repo.GetByIdAsync(avatarId, ct);
            if (avatar is null)
                throw new NotFoundException($"Avatar with ID {avatarId} was not found.");

            _repo.Remove(avatar);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
