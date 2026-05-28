using Application.Admin.Dashboard;
using Application.Admin.Settings;
using Application.Admin.ReadingSessions;
using Application.Admin.Users;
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

        /// <summary>
        /// Get all admin-configurable system settings.
        /// Example: TokensPerHour
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("settings")]
        public async Task<IActionResult> GetSettings(
            [FromServices] GetAppSettingsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        /// <summary>
        /// Update a specific system setting by its key.
        /// Example: PUT /api/admin/settings/TokensPerHour  { "value": "15" }
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("settings/{key}")]
        public async Task<IActionResult> UpdateSetting(
            string key,
            [FromBody] UpdateAppSettingRequest request,
            [FromServices] UpdateAppSettingHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(key, request, ct);
            return Ok(result);
        }

        /// <summary>
        /// Get reading sessions for a specific user.
        /// GET /api/admin/users/{userId}/reading-sessions?pageNumber=1&amp;pageSize=10&amp;completed=false
        /// </summary>
        [HttpGet("users/{userId}/reading-sessions")]
        public async Task<IActionResult> GetUserReadingSessions(
            int userId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? completed = null,
            [FromServices] GetUserSessionsHandler handler = null!,
            CancellationToken ct = default)
        {
            var request = new GetUserSessionsRequest(userId, pageNumber, pageSize, completed);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        /// <summary>
        /// Update a user's active status (activate or deactivate).
        /// PATCH /api/admin/users/{userId}/status
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPatch("users/{userId:int}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            int userId,
            [FromBody] UpdateUserStatusRequest request,
            [FromServices] UpdateUserStatusHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(userId, request, ct);
            return Ok(new { Message = $"User {(request.IsActive ? "activated" : "deactivated")} successfully." });
        }
    }
}

