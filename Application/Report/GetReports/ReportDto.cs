using Domain.Entities.Report;
using System;

namespace Application.Report.GetReports
{
    public record ReportDto(
        int Id,
        string ReporterName,
        string ReporterRole,
        string? Reason,
        string? CustomReason,
        string? Description,
        string Status,
        string? AdminFeedback,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );
}
