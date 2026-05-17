using System;

namespace Domain.Entities.Report
{
    /// <summary>Who submitted the report — detected from JWT role claim.</summary>
    public enum ReporterRole : byte
    {
        Reader = 0,
        Author = 1
    }

    /// <summary>Lifecycle status of a report ticket.</summary>
    public enum ReportStatus : byte
    {
        Waiting  = 0,
        InReview = 1,
        Done     = 2,
        Canceled = 3
    }

    /// <summary>
    /// A formal complaint/ticket submitted by a Reader or Author.
    /// Reason is chosen from the admin-managed ReportReason dropdown.
    /// </summary>
    public class Report
    {
        public int Id { get; private set; }

        // Who reported
        public int ReporterUserId { get; private set; }
        public ReporterRole ReporterRole { get; private set; }

        // Reason — FK to admin-managed dropdown, null if "Other" was selected
        public int? ReasonId { get; private set; }

        /// <summary>Filled in only when the reporter selects "Other".</summary>
        public string? CustomReason { get; private set; }

        /// <summary>Optional free-text description / body of the report.</summary>
        public string? Description { get; private set; }

        public ReportStatus Status { get; private set; } = ReportStatus.Waiting;

        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        /// <summary>Admin's reply / feedback shown to the reporter in their panel.</summary>
        public string? AdminFeedback { get; private set; }

        // Navigation Properties
        public UserEntity.User Reporter { get; private set; } = default!;
        public ReportReason? Reason { get; private set; }

        // EF Constructor
        private Report() { }

        public Report(
            int reporterUserId,
            ReporterRole reporterRole,
            int? reasonId,
            string? customReason,
            string? description)
        {
            if (reasonId is null && string.IsNullOrWhiteSpace(customReason))
                throw new ArgumentException("Either a ReasonId or a CustomReason is required.");

            if (customReason?.Length > 500)
                throw new ArgumentException("Custom reason must not exceed 500 characters.");

            if (description?.Length > 2000)
                throw new ArgumentException("Description must not exceed 2000 characters.");

            ReporterUserId = reporterUserId;
            ReporterRole   = reporterRole;
            ReasonId       = reasonId;
            CustomReason   = customReason?.Trim();
            Description    = description?.Trim();
            Status         = ReportStatus.Waiting;
            CreatedAt      = DateTime.UtcNow;
        }

        public void MarkInReview()
        {
            Status    = ReportStatus.InReview;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkDone(string? adminFeedback = null)
        {
            Status        = ReportStatus.Done;
            UpdatedAt     = DateTime.UtcNow;
            AdminFeedback = adminFeedback?.Trim();
        }

        public void Cancel(string? adminFeedback = null)
        {
            Status        = ReportStatus.Canceled;
            UpdatedAt     = DateTime.UtcNow;
            AdminFeedback = adminFeedback?.Trim();
        }

        /// <summary>Admin updates feedback only (without changing status).</summary>
        public void SetAdminFeedback(string? feedback)
        {
            AdminFeedback = feedback?.Trim();
            UpdatedAt     = DateTime.UtcNow;
        }
    }
}
