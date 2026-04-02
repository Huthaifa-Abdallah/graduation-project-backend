using Application.Abstractions;
using Application.Exceptions;
using Application.Otp.SendOtp;
using Domain.Entities.Otp;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.ForgotPassword
{
    public class ForgotPasswordHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly SendOtpHandler _sendOtpHandler;

        public ForgotPasswordHandler(
            IUserRepository userRepo,
            SendOtpHandler sendOtpHandler)
        {
            _userRepo = userRepo;
            _sendOtpHandler = sendOtpHandler;
        }

        public async Task Handle(ForgotPasswordRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ValidationException("Email is required.");

            var email = request.Email.Trim().ToLowerInvariant();

            // Check if user exists
            var user = await _userRepo.GetByEmailAsync(email, ct);
            if (user is null)
                throw new NotFoundException("No account found with this email.");

            // Generate and send OTP
            await _sendOtpHandler.Handle(new SendOtpRequest(email, OtpPurpose.ForgotPassword), ct);
        }
    }
}
