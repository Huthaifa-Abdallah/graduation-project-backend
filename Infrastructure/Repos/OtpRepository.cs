using Application.Abstractions;
using Domain.Entities.Otp;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class OtpRepository : IOtpRepository
    {
        private readonly ApplicationDbContext _context;

        public OtpRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(OtpCode otpCode, CancellationToken ct)
        {
            await _context.Set<OtpCode>().AddAsync(otpCode, ct);
        }

        public async Task<OtpCode?> GetLatestValidOtpAsync(string email, OtpPurpose purpose, CancellationToken ct)
        {
            return await _context.Set<OtpCode>()
                .Where(o => o.Email == email && o.Purpose == purpose && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<OtpCode?> GetLatestAsync(string email, OtpPurpose purpose, CancellationToken ct)
        {
            return await _context.Set<OtpCode>()
                .Where(o => o.Email == email && o.Purpose == purpose)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);
        }
    }
}
