using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.UserEntity
{
    public enum UserRole : byte
    {
        Admin = 0,
        Manager = 1,
        User = 2
    }
}
