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
        string? ProfilePictureUrl
    );
}
