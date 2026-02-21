using Domain.Entities.UserEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.UpdateUser
{
    public record UpdateUserRequest
        (
            string FirstName,
            string LastName,
            UserGender Gender,
            DateTime BirthDate
        );

}
