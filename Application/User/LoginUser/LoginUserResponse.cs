namespace Application.User.LoginUser
{
    public record LoginUserResponse(string Token, int UserId, string Email, string Role);
}
