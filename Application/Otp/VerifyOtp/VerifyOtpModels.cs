using Domain.Entities.Otp;

namespace Application.Otp.VerifyOtp
{
    public record VerifyOtpRequest(string Email, string Code, OtpPurpose Purpose);
    public record VerifyOtpResponse(bool Success, string Message);
}
