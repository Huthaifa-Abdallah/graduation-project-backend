using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Security;
using Domain.Entities.UserEntity;
// Alias to avoid naming conflicts with potential User class in other namespaces
using DomainUser = Domain.Entities.UserEntity.User;

namespace Application.User.Create_User
{
    public class CreateUserHandler
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _hasher;
        public CreateUserHandler(IUserRepository repo , IPasswordHasher hasher)
        {
            _repo = repo;
            _hasher = hasher;
        }

        public async Task<CreateUserResponse> Handle(CreateUserRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.FirstName))
                throw new ArgumentException("FirstName is required.");

            if (string.IsNullOrWhiteSpace(req.LastName))
                throw new ArgumentException("LastName is required.");

            if (string.IsNullOrWhiteSpace(req.Email))
                throw new ArgumentException("Email is required.");

            if(string.IsNullOrWhiteSpace(req.Password))
                throw new ArgumentException("Password is required.");

            if(string.IsNullOrWhiteSpace(req.ConfirmPassword))
                throw new ArgumentException("ConfirmPassword is required.");

            if(req.Password != req.ConfirmPassword)
                throw new ArgumentException("Password and ConfirmPassword do not match.");



            var email = req.Email.Trim().ToLowerInvariant();

            var exists = await _repo.EmailExistsAsync(email, excludeUserId: null, ct);

            if (exists)
                throw new InvalidOperationException("Email already exists.");

            var hashedPassword = _hasher.Hash(req.Password);

            var user = new DomainUser(
                firstName: req.FirstName.Trim(),
                lastName: req.LastName.Trim(),
                email: email,
                role: req.Role,
                gender: req.Gender,
                birthDate: req.BirthDate ,
                hashPassword : hashedPassword
            );

            await _repo.AddAsync(user, ct);
            await _repo.SaveChangesAsync(ct);

            return new CreateUserResponse(user.Id);
        }

    }
}
