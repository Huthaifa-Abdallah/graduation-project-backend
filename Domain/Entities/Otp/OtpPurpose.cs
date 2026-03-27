using System;

namespace Domain.Entities.Otp
{
    public enum OtpPurpose : byte
    {
        EmailVerification = 1,
        ForgotPassword = 2,
        ChangeEmail = 3
    }
}
