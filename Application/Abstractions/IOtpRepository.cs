using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Otp;

namespace Application.Abstractions
{
    public interface IOtpRepository
    {
        Task<OtpCode?> GetLatestValidOtpAsync(string email, OtpPurpose purpose, CancellationToken ct);
        Task<OtpCode?> GetLatestAsync(string email, OtpPurpose purpose, CancellationToken ct);
        Task AddAsync(OtpCode otpCode, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
