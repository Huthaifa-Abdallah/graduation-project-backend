using Application.User.Create_User;
using Application.User.DeleteUser;
using Application.User.GetUserByID;
using Application.User.GetUsers;
using Application.User.UpdateEmail;
using Application.User.UpdateUser;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    [HttpPost]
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

    [HttpGet("{id:int}")]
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

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromServices] GetUsersHandler handler,
        CancellationToken ct)
    {
        var users = await handler.Handle(ct);
        return Ok(users);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        [FromServices] UpdateUserHandler handler,
        int id,
        [FromBody] UpdateUserRequest request,
        CancellationToken ct)
    {
        await handler.Handle(id, request, ct);
        return NoContent();
    }

    [HttpPatch("{id:int}/email")]
    public async Task<IActionResult> UpdateEmail(
        [FromServices] UpdateUserEmailHandler handler,
        int id,
        [FromBody] UpdateUserEmailRequest request,
        CancellationToken ct)
    {
        await handler.Handle(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        [FromServices] DeleteUserHandler handler,
        int id,
        CancellationToken ct)
    {
        await handler.Handle(id, ct);
        return NoContent();
    }
}
