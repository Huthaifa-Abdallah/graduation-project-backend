namespace Application.User.ResetPassword
{
    public record ResetPasswordRequest(
        string Email,
        string OtpCode,
        string NewPassword,
        string ConfirmNewPassword
    );
}
