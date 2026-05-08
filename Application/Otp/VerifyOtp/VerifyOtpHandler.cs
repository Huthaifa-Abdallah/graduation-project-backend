using Application.Abstractions;
using Domain.Entities.Otp;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Otp.VerifyOtp
{
    public class VerifyOtpHandler
    {
        private readonly IOtpRepository _otpRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public VerifyOtpHandler(
            IOtpRepository otpRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _otpRepository = otpRepository;
            _userRepository = userRepository;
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

            // 3. Mark OTP as used
            otpCode.MarkAsUsed();

            // 4. If this is an email verification OTP, activate the user account
            if (request.Purpose == OtpPurpose.EmailVerification)
            {
                var user = await _userRepository.GetByEmailAsync(request.Email, ct);
                if (user is not null)
                {
                    user.Activate();
                    user.VerifyEmail();
                }
            }

            await _unitOfWork.SaveChangesAsync(ct);

            // 5. Return success
            return new VerifyOtpResponse(true, "Code verified successfully! You may proceed.");
        }
    }
}
