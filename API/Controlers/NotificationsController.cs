using Application.Notification.GetMyNotifications;
using Application.Notification.MarkAllAsRead;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        // GET api/notifications/user/5
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetMyNotifications(
            int userId,
            [FromServices] GetMyNotificationsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(userId, ct);
            return Ok(result);
        }

        // PUT api/notifications/user/5/mark-all-read
        [HttpPut("user/{userId}/mark-all-read")]
        public async Task<IActionResult> MarkAllAsRead(
            int userId,
            [FromServices] MarkAllNotificationsAsReadHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(userId, ct);
            return NoContent();
        }
    }
}
