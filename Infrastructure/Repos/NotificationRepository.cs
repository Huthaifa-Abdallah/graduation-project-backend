using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Infrastructure.Repos
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _db;

        public NotificationRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<List<NotificationEntity>> GetByUserIdAsync(int userId, CancellationToken ct)
        {
            return _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<NotificationEntity?> GetByIdAsync(int notificationId, CancellationToken ct)
        {
            return _db.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId, ct);
        }

        public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct)
        {
            return _db.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead, ct);
        }

        public async Task AddAsync(NotificationEntity notification, CancellationToken ct)
        {
            await _db.Notifications.AddAsync(notification, ct);
        }

        public async Task MarkAllAsReadAsync(int userId, CancellationToken ct)
        {
            await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true), ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
