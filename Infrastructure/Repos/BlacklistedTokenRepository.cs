using Application.Abstractions;
using Domain.Entities.UserEntity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class BlacklistedTokenRepository : IBlacklistedTokenRepository
    {
        private readonly ApplicationDbContext _context;

        public BlacklistedTokenRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(BlacklistedToken token, CancellationToken ct = default)
        {
            await _context.BlacklistedTokens.AddAsync(token, ct);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> IsBlacklistedAsync(string token, CancellationToken ct = default)
        {
            return await _context.BlacklistedTokens.AnyAsync(t => t.Token == token, ct);
        }
    }
}
