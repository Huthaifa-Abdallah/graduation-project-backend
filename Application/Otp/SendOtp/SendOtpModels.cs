using Domain.Entities.Otp;

namespace Application.Otp.SendOtp
{
    public record SendOtpRequest(string Email, OtpPurpose Purpose, string? NewEmail = null);
    public record SendOtpResponse(bool Success, string Message);
}
