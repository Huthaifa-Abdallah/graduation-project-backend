using Application.Abstractions;
using Domain.Entities.Otp;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Otp.VerifyOtp
{
    public class VerifyOtpHandler
    {
        private readonly IOtpRepository _otpRepository;
        private readonly IUnitOfWork _unitOfWork;

        public VerifyOtpHandler(IOtpRepository otpRepository,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _otpRepository = otpRepository;
        }

        public async Task<VerifyOtpResponse> Handle(VerifyOtpRequest request, CancellationToken ct)
        {
            // 1. Get the latest valid OTP from DB
            var otpCode = await _otpRepository.GetLatestValidOtpAsync(request.Email, request.Purpose, ct);

            // 2. Perform validations
            if (otpCode == null)
            {
                return new VerifyOtpResponse(false, "No valid verification code found.");
            }

            if (!otpCode.IsValid(request.Code))
            {
                return new VerifyOtpResponse(false, "Invalid or expired code.");
            }

            // 3. Mark it as used
            otpCode.MarkAsUsed();
            await _unitOfWork.SaveChangesAsync(ct);

            // 4. Return success
            return new VerifyOtpResponse(true, "Code verified successfully! You may proceed.");
        }
    }
}
