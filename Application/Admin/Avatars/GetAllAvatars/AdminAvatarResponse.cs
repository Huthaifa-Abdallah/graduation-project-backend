using System;

namespace Application.Admin.Avatars.GetAllAvatars
{
    public record AdminAvatarResponse(
        int Id,
        string Name,
        string ImageUrl,
        bool IsActive,
        DateTime CreatedAt
    );
}
