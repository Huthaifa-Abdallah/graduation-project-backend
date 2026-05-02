using Domain.Entities.UserEntity;
using System;

namespace Application.User.EditProfile
{
    public record EditProfileRequest(
        string FirstName,
        string LastName,
        UserGender Gender,
        DateTime BirthDate,
        bool IsPrivateProfile,
        /// <summary>
        /// The ID of an active avatar from the Avatars referential table.
        /// Null means the user has no avatar selected.
        /// </summary>
        int? AvatarId,
        /// <summary>
        /// The daily reading goal in minutes. Only applied if the user has the 'Reader' role.
        /// </summary>
        int? DailyGoal = null
    );
}
