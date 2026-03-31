using System;
using Domain.Entities.Notification;

namespace Application.Notification.Common
{
    public record NotificationResponse(
        int Id,
        NotificationType Type,
        string Title,
        string Message,
        bool IsRead,
        DateTime CreatedAt
    );
}
