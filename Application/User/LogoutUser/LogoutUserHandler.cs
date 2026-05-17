using Application.Abstractions;
using Domain.Entities.UserEntity;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.LogoutUser
{
    public class LogoutUserHandler
    {
        private readonly IBlacklistedTokenRepository _blacklistedTokenRepository;

        public LogoutUserHandler(IBlacklistedTokenRepository blacklistedTokenRepository)
        {
            _blacklistedTokenRepository = blacklistedTokenRepository;
        }

        public async Task Handle(string token, DateTime expiryDate, CancellationToken ct)
        {
            var blacklistedToken = new BlacklistedToken
            {
                Token = token,
                ExpiryDate = expiryDate
            };

            await _blacklistedTokenRepository.AddAsync(blacklistedToken, ct);
        }
    }
}
