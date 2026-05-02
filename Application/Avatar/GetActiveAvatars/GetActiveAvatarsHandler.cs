using Application.Abstractions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Avatar.GetActiveAvatars
{
    public class GetActiveAvatarsHandler
    {
        private readonly IAvatarRepository _repo;

        public GetActiveAvatarsHandler(IAvatarRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<AvatarResponse>> Handle(CancellationToken ct)
        {
            var avatars = await _repo.GetActiveAsync(ct);

            return avatars
                .Select(a => new AvatarResponse(a.Id, a.Name, a.ImageUrl))
                .ToList();
        }
    }
}
