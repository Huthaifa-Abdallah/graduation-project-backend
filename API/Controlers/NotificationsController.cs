using Application.Notification.GetMyNotifications;
using Application.Notification.MarkAllAsRead;
using Application.Notification.MarkOneAsRead;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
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

        /// <summary>
        /// Mark a single notification as read by its ID.
        /// PATCH api/notifications/user/{userId}/{notificationId}/mark-read
        /// </summary>
        [HttpPatch("user/{userId}/{notificationId}/mark-read")]
        public async Task<IActionResult> MarkOneAsRead(
            int userId,
            int notificationId,
            [FromServices] MarkNotificationAsReadHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(userId, notificationId, ct);
            return NoContent();
        }
    }
}
