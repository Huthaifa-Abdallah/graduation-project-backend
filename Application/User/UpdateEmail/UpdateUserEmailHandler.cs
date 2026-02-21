using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Application.Abstractions;

namespace Application.User.UpdateEmail
{
    public class UpdateUserEmailHandler
    {

        private readonly IUserRepository _repo;

        public UpdateUserEmailHandler(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int id, UpdateUserEmailRequest req, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) throw new KeyNotFoundException("User not found.");

            if (string.IsNullOrWhiteSpace(req.Email))
                throw new ArgumentException("Email is required.");

            var email = req.Email.Trim().ToLowerInvariant();

            // Unique check excluding current user
            var exists = await _repo.EmailExistsAsync(email, excludeUserId: id, ct);
            if (exists)
                throw new InvalidOperationException("Email already exists.");

            user.UpdateUserEmail(email);

            await _repo.SaveChangesAsync(ct);
        }
    }
}
