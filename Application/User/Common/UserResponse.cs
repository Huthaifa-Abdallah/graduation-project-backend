using Domain.Entities.UserEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
namespace Application.User.Common
{
    public record UserResponse(
             int Id,
             string FirstName,
             string LastName,
             string Email,
             UserRole Role,
             UserGender Gender,
             DateTime BirthDate,
             DateTime CreatedAt,
             bool IsActive,
             string? AvatarImageUrl = null,
             int? ReaderProfileId = null,
             int? AuthorProfileId = null
         )
    {
    }
}
