using Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.User.UpdateUser
{
    public class UpdateUserHandler
    {
        private readonly IUserRepository _repo;

        public UpdateUserHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int id, UpdateUserRequest req, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) throw new KeyNotFoundException("User not found.");

            if (string.IsNullOrWhiteSpace(req.FirstName))
                throw new ArgumentException("FirstName is required.");

            if (string.IsNullOrWhiteSpace(req.LastName))
                throw new ArgumentException("LastName is required.");

            user.UpdateUserPersonalInfo(
                firstName: req.FirstName.Trim(),
                lastName: req.LastName.Trim(),
                gender: req.Gender,
                birthDate: req.BirthDate
            );

            await _repo.SaveChangesAsync(ct);
        }
    }
}
