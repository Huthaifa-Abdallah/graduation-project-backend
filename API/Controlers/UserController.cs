using Application.User.Create_User;
using Application.User.DeleteUser;
using Application.User.GetUserByID;
using Application.User.GetUsers;
using Application.User.UpdateEmail;
using Application.User.UpdateUser;
using Application.User.LoginUser;
using Application.User.GetMe;
using Application.User.ForgotPassword;
using Application.User.ResetPassword;
using Application.User.EditProfile;
using Application.User.GetReaderProfile;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Application.User.LogoutUser;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authentication;

namespace API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromServices] LoginUserHandler handler,
        [FromBody] LoginUserRequest request,
        CancellationToken ct)
    {
        var result = await handler.Handle(request, ct);
        return Ok(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromServices] LogoutUserHandler handler,
        CancellationToken ct)
    {
        var token = await HttpContext.GetTokenAsync("access_token");
        
        if (string.IsNullOrEmpty(token))
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            if (authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }
        }

        if (string.IsNullOrEmpty(token))
            return BadRequest("Token is missing.");

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var expiry = jwt.ValidTo;

        await handler.Handle(token, expiry, ct);

        return Ok(new { Message = "Successfully logged out." });
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        [FromServices] ForgotPasswordHandler handler,
        [FromBody] ForgotPasswordRequest request,
        CancellationToken ct)
    {
        await handler.Handle(request, ct);
        return Ok(new { Message = "OTP code has been sent to your email." });
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        [FromServices] ResetPasswordHandler handler,
        [FromBody] ResetPasswordRequest request,
        CancellationToken ct)
    {
        await handler.Handle(request, ct);
        return Ok(new { Message = "Password has been successfully changed." });
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(
        [FromServices] GetMyProfileHandler handler,
        CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized("Valid user identifier not found in token.");

        var profile = await handler.Handle(userId, ct);
        return Ok(profile);
    }

    [HttpPut("profile/edit")]
    public async Task<IActionResult> EditProfile(
        [FromServices] EditProfileHandler handler,
        [FromBody] EditProfileRequest request,
        CancellationToken ct)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
        if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
            return Unauthorized("Valid user identifier not found in token.");

        await handler.Handle(userId, request, ct);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("/api/readers/{id:int}")]
    public async Task<IActionResult> GetReaderProfile(
        [FromServices] GetReaderProfileHandler handler,
        int id,
        CancellationToken ct)
    {
        var profile = await handler.Handle(id, ct);
        return Ok(profile);
    }

    [AllowAnonymous]
    [HttpPost("create")]
    public async Task<IActionResult> Create(
        [FromServices] CreateUserHandler handler,
        [FromBody] CreateUserRequest request,
        CancellationToken ct)
    {
        var result = await handler.Handle(request, ct);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("getbyid/{id:int}")]
    public async Task<IActionResult> GetById(
        [FromServices] GetUserByIdHandler handler,
        int id,
        CancellationToken ct)
    {
        var user = await handler.Handle(id, ct);

        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("getall")]
    public async Task<IActionResult> GetAll(
        [FromQuery] Domain.Entities.UserEntity.UserRole? role,
        [FromServices] GetUsersHandler handler,
        CancellationToken ct)
    {
        var users = await handler.Handle(role, ct);
        return Ok(users);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("update/{id:int}")]
    public async Task<IActionResult> Update(
        [FromServices] UpdateUserHandler handler,
        int id,
        [FromBody] UpdateUserRequest request,
        CancellationToken ct)
    {
        await handler.Handle(id, request, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("updateemail/{id:int}/email")]
    public async Task<IActionResult> UpdateEmail(
        [FromServices] UpdateUserEmailHandler handler,
        int id,
        [FromBody] UpdateUserEmailRequest request,
        CancellationToken ct)
    {
        await handler.Handle(id, request, ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(
        [FromServices] DeleteUserHandler handler,
        int id,
        CancellationToken ct)
    {
        await handler.Handle(id, ct);
        return NoContent();
    }
}