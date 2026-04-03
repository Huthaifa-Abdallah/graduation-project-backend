using Application.Admin.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard(
            [FromServices] GetAdminDashboardHandler handler,
            CancellationToken ct)
        {
            var stats = await handler.Handle(ct);
            return Ok(stats);
        }
    }
}
