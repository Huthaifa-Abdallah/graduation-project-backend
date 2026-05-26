using System;
using Domain.Entities.UserEntity;

namespace Domain.Entities.Notification
{
    public enum NotificationType : byte
    {
        DailyReminder = 0,
        StreakWarning = 1,
        BookPublished = 2,
        PublisherRequestApproved = 3,
        PublisherRequestRejected = 4,
        DiscountSubmitted = 5,
        DiscountApproved = 6,
        DiscountRejected = 7,
        DiscountActivated = 8,
        DiscountExpired = 9,
        TokensDeducted = 10,
        TokensRefunded = 11,
        ReportResolved = 12,
        ReportCanceled = 13
    }

    public class Notification
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }

        public NotificationType Type { get; private set; }
        public string Title { get; private set; } = default!;
        public string Message { get; private set; } = default!;
        public bool IsRead { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation Properties
        public User User { get; private set; } = default!;

        // EF Constructor
        private Notification() { }

        public Notification(int userId, NotificationType type, string title, string message)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required", nameof(title));

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message is required", nameof(message));

            UserId = userId;
            Type = type;
            Title = title;
            Message = message;
            IsRead = false;
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}