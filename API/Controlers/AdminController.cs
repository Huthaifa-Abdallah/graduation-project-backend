using Application.Admin.Dashboard;
using Application.Admin.Settings;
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
    }
}
