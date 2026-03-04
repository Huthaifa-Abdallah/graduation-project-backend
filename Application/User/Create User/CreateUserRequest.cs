using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.UserEntity;
namespace Application.User.Create_User
{
    public record CreateUserRequest
     (
         string FirstName,
         string LastName,
         string Email,
         UserRole Role,
         UserGender Gender,
         DateTime BirthDate,
         string Password,
         string ConfirmPassword
     );
}