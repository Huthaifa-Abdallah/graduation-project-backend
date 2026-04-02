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

namespace API.Controllers;

[Authorize]
[ApiController]
[Route("api/users")]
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

    [HttpGet("getall")]
    public async Task<IActionResult> GetAll(
        [FromServices] GetUsersHandler handler,
        CancellationToken ct)
    {
        var users = await handler.Handle(ct);
        return Ok(users);
    }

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