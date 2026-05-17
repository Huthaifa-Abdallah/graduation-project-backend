using Domain.Entities.Report;
using System;

namespace Application.Report.GetMyReports
{
    public record MyReportDto(
        int Id,
        string? Reason,
        string? CustomReason,
        string? Description,
        string Status,
        string? AdminFeedback,
        DateTime SubmittedAt,
        DateTime? UpdatedAt
    );
}
