using Application.Abstractions;
using Application.Security;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.LoginUser
{
    public class LoginUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtProvider _jwtProvider;

        public LoginUserHandler(
            IUserRepository userRepository, 
            IPasswordHasher passwordHasher, 
            IJwtProvider jwtProvider)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtProvider = jwtProvider;
        }

        public async Task<LoginUserResponse> Handle(LoginUserRequest request, CancellationToken ct)
        {
            // 1. Check if the user exists with this email
            var user = await _userRepository.GetByEmailAsync(request.Email.Trim(), ct);
            
            if (user is null)
                throw new UnauthorizedAccessException("Invalid email or password.");

            // 2. Mathematically check if the written password hashes to the saved DB hash
            bool isPasswordValid = _passwordHasher.Verify(request.Password, user.PasswordHash);
            
            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid email or password.");

            // 3. User is valid! We generate the secure Session token
            var token = _jwtProvider.GenerateToken(user);

            // 4. Return it exactly as planned!
            return new LoginUserResponse(token, user.Id, user.Email);
        }
    }
}
