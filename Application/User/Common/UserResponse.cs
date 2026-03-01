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
             string HashPassword,
             bool IsActive
         )
    {
        public UserResponse(int id, string firstName, string lastName,
            string email, UserRole role, UserGender gender, DateTime birthDate, DateTime createdAt)
            : this(id, firstName, lastName, email, role, gender, birthDate, createdAt, string.Empty, false)
        {
        }
    }
}
