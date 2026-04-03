using Application.Author.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorDashboardController : ControllerBase
    {
        [Authorize(Roles = "Author")]
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard(
            [FromServices] GetAuthorDashboardHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var stats = await handler.Handle(userId, ct);
            return Ok(stats);
        }
    }
}
