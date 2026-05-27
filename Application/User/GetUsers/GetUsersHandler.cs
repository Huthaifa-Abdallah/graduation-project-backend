using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Abstractions;
using Application.User.Common;
using Domain.Entities.UserEntity;
namespace Application.User.GetUsers
{
    public class GetUsersHandler
    {
        private readonly IUserRepository _repo;

        public GetUsersHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<UserResponse>> Handle(UserRole? role, CancellationToken ct)
        {
            var users = role.HasValue
                ? await _repo.GetByRoleAsync(role.Value, ct)
                : await _repo.GetAllAsync(ct);
 
            return users.Select(user => new UserResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.Role,
                (UserGender)user.Gender,
                user.BirthDate,
                user.CreatedAt,
                user.IsActive,
                user.Avatar?.ImageUrl,
                user.ReaderProfile?.Id,
                user.AuthorProfile?.Id
            )).ToList();
        }
    }
}