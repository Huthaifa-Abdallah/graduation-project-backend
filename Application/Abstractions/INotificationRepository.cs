using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Abstractions
{
    public interface INotificationRepository
    {
        Task<List<NotificationEntity>> GetByUserIdAsync(int userId, CancellationToken ct);
        Task<NotificationEntity?> GetByIdAsync(int notificationId, CancellationToken ct);
        Task<int> GetUnreadCountAsync(int userId, CancellationToken ct);
        Task AddAsync(NotificationEntity notification, CancellationToken ct);
        Task MarkAllAsReadAsync(int userId, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
