using Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.User.Common;

namespace Application.User.GetUserByID
{
    public class GetUserByIdHandler
    {
        private readonly IUserRepository _repo;

        public GetUserByIdHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<UserResponse?> Handle(int id, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) return null;

            return new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.Role,
                user.Gender,
                user.BirthDate,
                user.CreatedAt,
                user.IsActive,
                user.Avatar?.ImageUrl
            );
        }
    }
}