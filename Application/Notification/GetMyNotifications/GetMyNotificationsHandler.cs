using Application.Abstractions;
using Application.Notification.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Notification.GetMyNotifications
{
    public class GetMyNotificationsHandler
    {
        private readonly INotificationRepository _repo;

        public GetMyNotificationsHandler(INotificationRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<NotificationResponse>> Handle(int userId, CancellationToken ct)
        {
            var notifications = await _repo.GetByUserIdAsync(userId, ct);

            return notifications.Select(n => new NotificationResponse(
                n.Id,
                n.Type,
                n.Title,
                n.Message,
                n.IsRead,
                n.CreatedAt
            )).ToList();
        }
    }
}
