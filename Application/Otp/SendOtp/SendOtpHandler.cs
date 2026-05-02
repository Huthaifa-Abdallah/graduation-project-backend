using Microsoft.Extensions.DependencyInjection;
using Application.Abstractions;
using Domain.Entities.Otp;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Otp.SendOtp
{
    public class SendOtpHandler
    {
        private readonly IOtpRepository _otpRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceScopeFactory _scopeFactory;

        public SendOtpHandler(IOtpRepository otpRepository, IServiceScopeFactory scopeFactory,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _otpRepository = otpRepository;
            _scopeFactory = scopeFactory;
        }

        public async Task<SendOtpResponse> Handle(SendOtpRequest request, CancellationToken ct)
        {
            if (request == null)
                return new SendOtpResponse(false, "Invalid request.");

            // 1. Generate a 4-digit code
            var random = new Random();
            string code = random.Next(1000, 9999).ToString();

            // 2. Determine target email (use NewEmail if provided and not empty, else use original Email)
            // Also ignore "string" as that is the default Swagger placeholder
            string?targetEmail = !string.IsNullOrWhiteSpace(request.NewEmail) && request.NewEmail != "string"
                ? request.NewEmail 
                : request.Email;

            if (string.IsNullOrWhiteSpace(targetEmail))
                return new SendOtpResponse(false, "Email is required.");

            // 3. Create and add OTP to DB
            var otpCode = new OtpCode(targetEmail, code, request.Purpose, request.NewEmail);
            await _otpRepository.AddAsync(otpCode, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            // 4. Send Email
            string subject = request.Purpose switch
            {
                OtpPurpose.EmailVerification => "Readora - Verify Your Email",
                OtpPurpose.ForgotPassword   => "Readora - Password Reset Code",
                OtpPurpose.ChangeEmail     => "Readora - Confirm New Email",
                _ => "Readora - Verification Code"
            };

            string body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #ddd;'>
                    <h2 style='color: #4CAF50;'>Verification Code</h2>
                    <p>Hello,</p>
                    <p>Your verification code for <strong>{request.Purpose}</strong> is:</p>
                    <div style='background-color: #f9f9f9; padding: 15px; font-size: 24px; font-weight: bold; text-align: center; border-radius: 5px;'>
                        {code}
                    </div>
                    <p>This code will expire in 1 minute.</p>
                    <p>If you did not request this code, please ignore this email.</p>
                    <hr />
                    <p style='font-size: 12px; color: #777;'>Sent by Readora Platform</p>
                </div>";

            // 4. Send Email in Background
            _ = Task.Run(async () =>
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
                    await emailService.SendSmtpEmailAsync(targetEmail, subject, body, CancellationToken.None);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SendOtpHandler] Background email failed: {ex.Message}");
                }
            });

            return new SendOtpResponse(true, "Verification code sent successfully. Please check your email.");
        }
    }
}
