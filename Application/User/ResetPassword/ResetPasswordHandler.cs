using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Otp;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.ResetPassword
{
    public class ResetPasswordHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IOtpRepository _otpRepo;
        private readonly IUnitOfWork _unitOfWork;

        public ResetPasswordHandler(
            IUserRepository userRepo,
            IOtpRepository otpRepo,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _otpRepo = otpRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ResetPasswordRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ValidationException("Email is required.");
            if (string.IsNullOrWhiteSpace(request.OtpCode))
                throw new ValidationException("OTP code is required.");
            if (string.IsNullOrWhiteSpace(request.NewPassword))
                throw new ValidationException("New password is required.");
            if (request.NewPassword != request.ConfirmNewPassword)
                throw new ValidationException("Password and Confirm Password do not match.");

            var email = request.Email.Trim().ToLowerInvariant();

            // 1. Validate User
            var user = await _userRepo.GetByEmailAsync(email, ct);
            if (user is null)
                throw new NotFoundException("No account found with this email.");

            // 2. Validate OTP
            var otpCode = await _otpRepo.GetLatestValidOtpAsync(email, OtpPurpose.ForgotPassword, ct);
            if (otpCode is null || !otpCode.IsValid(request.OtpCode))
                throw new ValidationException("Invalid or expired OTP code.");

            // 3. Mark OTP as used
            otpCode.MarkAsUsed();

            // 4. Update Password
            var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.SetPasswordHash(newPasswordHash);

            // 5. Save changes transactionally
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
