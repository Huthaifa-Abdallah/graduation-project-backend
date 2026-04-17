using Domain.Entities.Report;
using System;

namespace Application.Report.GetReports
{
    public record ReportDto(
        int Id,
        string ReporterName,
        string Reason,
        ReportTargetType TargetType,
        int TargetId,
        ReportStatus Status,
        DateTime CreatedAt,
        string? AdminNote
    );
}
