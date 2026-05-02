using Application.Avatar.GetActiveAvatars;
using Application.Admin.Avatars.AddAvatar;
using Application.Admin.Avatars.GetAllAvatars;
using Application.Admin.Avatars.ToggleAvatar;
using Application.Admin.Avatars.DeleteAvatar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [AllowAnonymous]
    public class AvatarsController : ControllerBase
    {
        // ─── User Endpoints ──────────────────────────────────────────────────

        /// <summary>Returns all active avatars for the user avatar picker.</summary>
        [HttpGet("api/avatars")]
        public async Task<IActionResult> GetActiveAvatars(
            [FromServices] GetActiveAvatarsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        // ─── Admin Endpoints ─────────────────────────────────────────────────

        /// <summary>Returns ALL avatars (active + inactive) for the admin panel.</summary>
        [HttpGet("api/admin/avatars")]
        public async Task<IActionResult> GetAllAvatars(
            [FromServices] GetAllAvatarsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        /// <summary>Adds a new avatar to the referential table.</summary>
        [HttpPost("api/admin/avatars")]
        public async Task<IActionResult> AddAvatar(
            [FromBody] AddAvatarRequest request,
            [FromServices] AddAvatarHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(request, ct);
            return Ok(new { message = "Avatar added successfully." });
        }

        /// <summary>Toggles an avatar's active state on or off.</summary>
        [HttpPatch("api/admin/avatars/{id:int}/toggle")]
        public async Task<IActionResult> ToggleAvatar(
            int id,
            [FromBody] ToggleAvatarRequest request,
            [FromServices] ToggleAvatarHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, request, ct);
            return Ok(new { message = $"Avatar {(request.IsActive ? "enabled" : "disabled")} successfully." });
        }

        /// <summary>Hard-deletes an avatar. Affected users' AvatarId becomes null automatically.</summary>
        [HttpDelete("api/admin/avatars/{id:int}")]
        public async Task<IActionResult> DeleteAvatar(
            int id,
            [FromServices] DeleteAvatarHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return Ok(new { message = "Avatar deleted successfully." });
        }
    }
}
