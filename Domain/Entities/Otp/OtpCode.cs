using System;

namespace Domain.Entities.Otp
{
    public class OtpCode
    {
        public int Id { get; private set; }
        public string Email { get; private set; } = default!;
        public string Code { get; private set; } = default!;
        public OtpPurpose Purpose { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public bool IsUsed { get; private set; }
        public string? NewEmail { get; private set; } // Optional: used only for ChangeEmail flow

        // EF-required private constructor
        private OtpCode() { }

        public OtpCode(string email, string code, OtpPurpose purpose, string? newEmail = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(email));

            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("OTP code is required", nameof(code));

            Email = email;
            Code = code;
            Purpose = purpose;
            NewEmail = newEmail;
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = DateTime.UtcNow.AddMinutes(10); // 10-minute expiry (industry standard)
            IsUsed = false;
        }

        public void MarkAsUsed()
        {
            IsUsed = true;
        }

        public bool IsValid(string code)
        {
            return !IsUsed && 
                   ExpiresAt > DateTime.UtcNow && 
                   Code == code;
        }
    }
}
