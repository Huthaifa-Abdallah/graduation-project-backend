using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Security;

namespace Infrastructure.Repos
{
    public class BCryptPasswordHasher :  IPasswordHasher
    {
        public string Hash(string plainPassword)
        => BCrypt.Net.BCrypt.HashPassword(plainPassword);

        public bool Verify(string plainPassword, string passwordHash)
            => BCrypt.Net.BCrypt.Verify(plainPassword, passwordHash);
    }
}
