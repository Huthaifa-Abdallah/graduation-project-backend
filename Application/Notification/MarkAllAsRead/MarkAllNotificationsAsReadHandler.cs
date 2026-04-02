using Application.Abstractions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Notification.MarkAllAsRead
{
    public class MarkAllNotificationsAsReadHandler
    {
        private readonly INotificationRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public MarkAllNotificationsAsReadHandler(INotificationRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int userId, CancellationToken ct)
        {
            await _repo.MarkAllAsReadAsync(userId, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
