using Application.Abstractions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Notification.MarkAllAsRead
{
    public class MarkAllNotificationsAsReadHandler
    {
        private readonly INotificationRepository _repo;

        public MarkAllNotificationsAsReadHandler(INotificationRepository repo)
        {
            _repo = repo;
        }

        public async Task Handle(int userId, CancellationToken ct)
        {
            await _repo.MarkAllAsReadAsync(userId, ct);
            await _repo.SaveChangesAsync(ct);
        }
    }
}
