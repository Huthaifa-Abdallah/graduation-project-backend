namespace Domain.Entities.Report
{
    /// <summary>Who the reason applies to in the dropdown.</summary>
    public enum ReasonAppliesTo : byte
    {
        Reader = 0,
        Author = 1,
        Both   = 2
    }

    /// <summary>
    /// An admin-managed reason that appears in the report submission dropdown.
    /// System-default reasons are seeded and cannot be deleted.
    /// </summary>
    public class ReportReason
    {
        public int Id { get; private set; }
        public string Label { get; private set; } = default!;
        public ReasonAppliesTo AppliesTo { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsSystemDefault { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // EF Constructor
        private ReportReason() { }

        public ReportReason(string label, ReasonAppliesTo appliesTo, bool isSystemDefault = false)
        {
            if (string.IsNullOrWhiteSpace(label))
                throw new ArgumentException("Reason label is required.");
            if (label.Length > 200)
                throw new ArgumentException("Reason label must not exceed 200 characters.");

            Label           = label.Trim();
            AppliesTo       = appliesTo;
            IsActive        = true;
            IsSystemDefault = isSystemDefault;
            CreatedAt       = DateTime.UtcNow;
        }

        public void Update(string label, ReasonAppliesTo appliesTo)
        {
            if (string.IsNullOrWhiteSpace(label))
                throw new ArgumentException("Reason label is required.");
            if (label.Length > 200)
                throw new ArgumentException("Reason label must not exceed 200 characters.");

            Label     = label.Trim();
            AppliesTo = appliesTo;
        }

        public void Activate()   => IsActive = true;
        public void Deactivate() => IsActive = false;
    }
}
