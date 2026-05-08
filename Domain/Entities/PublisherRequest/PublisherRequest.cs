using System;
using Domain.Entities.UserEntity;

namespace Domain.Entities.PublisherRequest
{
    public enum PublisherRequestStatus : byte
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public enum RequestType : byte
    {
        NewBook = 0,
        ModifyBook = 1,
        RemoveBook = 2,
        GeneralInquiry = 3
    }

    public class PublisherRequest
    {
        public int Id { get; private set; }
        public int AuthorProfileId { get; private set; }
        public int? ReviewedByAdminId { get; private set; }

        public RequestType Type { get; private set; }
        public int? TargetBookId { get; private set; }

        public string RequestMessage { get; private set; } = default!;
        public PublisherRequestStatus Status { get; private set; }
        public string? AdminNotes { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? ReviewedAt { get; private set; }

        // 🔧 Navigation Properties
        public AuthorProfile.AuthorProfile AuthorProfile { get; private set; } = default!;
        public User? ReviewedByAdmin { get; private set; }

        // EF Constructor
        private PublisherRequest() { }

        public PublisherRequest(int authorProfileId, RequestType type, string requestMessage, int? targetBookId = null)
        {
            if (string.IsNullOrWhiteSpace(requestMessage))
                throw new ArgumentException("Request message is required", nameof(requestMessage));

            if ((type == RequestType.ModifyBook || type == RequestType.RemoveBook) && targetBookId == null)
                throw new ArgumentException("TargetBookId is required when modifying or removing a book", nameof(targetBookId));

            AuthorProfileId = authorProfileId;
            Type = type;
            TargetBookId = targetBookId;
            RequestMessage = requestMessage;
            Status = PublisherRequestStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void Approve(int adminId, string? notes = null)
        {
            if (Status != PublisherRequestStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be approved");

            Status = PublisherRequestStatus.Approved;
            ReviewedByAdminId = adminId;
            AdminNotes = notes;
            ReviewedAt = DateTime.UtcNow;
        }

        public void Reject(int adminId, string? notes = null)
        {
            if (Status != PublisherRequestStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be rejected");

            Status = PublisherRequestStatus.Rejected;
            ReviewedByAdminId = adminId;
            AdminNotes = notes;
            ReviewedAt = DateTime.UtcNow;
        }
    }
}