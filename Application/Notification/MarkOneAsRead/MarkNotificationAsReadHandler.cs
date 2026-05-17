using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Notification.MarkOneAsRead
{
    public class MarkNotificationAsReadHandler
    {
        private readonly INotificationRepository _notificationRepo;

        public MarkNotificationAsReadHandler(INotificationRepository notificationRepo)
        {
            _notificationRepo = notificationRepo;
        }

        public async Task Handle(int userId, int notificationId, CancellationToken ct)
        {
            var notification = await _notificationRepo.GetByIdAsync(notificationId, ct);

            if (notification is null)
                throw new NotFoundException("Notification not found.");

            // Security check: ensure the notification belongs to the requesting user
            if (notification.UserId != userId)
                throw new UnauthorizedAccessException("You do not have permission to mark this notification as read.");

            if (notification.IsRead)
                return; // Already read, nothing to do

            notification.MarkAsRead();
            await _notificationRepo.SaveChangesAsync(ct);
        }
    }
}
