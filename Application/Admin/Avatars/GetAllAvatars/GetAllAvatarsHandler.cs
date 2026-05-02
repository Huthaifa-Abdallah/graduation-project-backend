using Application.Abstractions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.Avatars.GetAllAvatars
{
    public class GetAllAvatarsHandler
    {
        private readonly IAvatarRepository _repo;

        public GetAllAvatarsHandler(IAvatarRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<AdminAvatarResponse>> Handle(CancellationToken ct)
        {
            var avatars = await _repo.GetAllAsync(ct);

            return avatars
                .Select(a => new AdminAvatarResponse(
                    Id: a.Id,
                    Name: a.Name,
                    ImageUrl: a.ImageUrl,
                    IsActive: a.IsActive,
                    CreatedAt: a.CreatedAt))
                .ToList();
        }
    }
}
