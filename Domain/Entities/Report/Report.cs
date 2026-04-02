using System;

namespace Domain.Entities.Report
{
    /// <summary>What the report targets — a Book or a BookReview.</summary>
    public enum ReportTargetType : byte
    {
        Book   = 0,
        Review = 1
    }

    /// <summary>Lifecycle of a report tracked by the admin team.</summary>
    public enum ReportStatus : byte
    {
        Pending  = 0,
        Reviewed = 1,
        Resolved = 2,
        Rejected = 3
    }

    /// <summary>
    /// A formal complaint submitted by any authenticated user against a Book or a BookReview.
    /// </summary>
    public class Report
    {
        public int Id { get; private set; }

        // Who reported
        public int ReporterUserId { get; private set; }

        // What was reported
        public ReportTargetType TargetType { get; private set; }

        /// <summary>BookId when TargetType == Book; BookReview.Id when TargetType == Review.</summary>
        public int TargetId { get; private set; }

        public string Reason { get; private set; } = default!;
        public ReportStatus Status { get; private set; } = ReportStatus.Pending;

        public DateTime CreatedAt { get; private set; }
        public DateTime? ResolvedAt { get; private set; }

        /// <summary>Optional note left by an admin when resolving/rejecting.</summary>
        public string? AdminNote { get; private set; }

        // Navigation Properties
        public UserEntity.User Reporter { get; private set; } = default!;

        // EF Constructor
        private Report() { }

        public Report(int reporterUserId, ReportTargetType targetType, int targetId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Report reason is required.", nameof(reason));

            if (reason.Length > 1000)
                throw new ArgumentException("Report reason must not exceed 1000 characters.", nameof(reason));

            ReporterUserId = reporterUserId;
            TargetType     = targetType;
            TargetId       = targetId;
            Reason         = reason.Trim();
            Status         = ReportStatus.Pending;
            CreatedAt      = DateTime.UtcNow;
        }

        public void Resolve(string? adminNote = null)
        {
            Status      = ReportStatus.Resolved;
            ResolvedAt  = DateTime.UtcNow;
            AdminNote   = adminNote;
        }

        public void Reject(string? adminNote = null)
        {
            Status      = ReportStatus.Rejected;
            ResolvedAt  = DateTime.UtcNow;
            AdminNote   = adminNote;
        }

        public void MarkAsReviewed()
        {
            Status = ReportStatus.Reviewed;
        }
    }
}
