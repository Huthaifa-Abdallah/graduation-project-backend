using Domain.Entities.UserEntity;
using System;

namespace Application.User.Create_User
{
    public record CreateUserRequest(
        string FirstName,
        string LastName,
        string Email,
        string Password,
        string ConfirmPassword,
        UserRole Role,
        UserGender Gender,
        DateTime BirthDate
    );
}