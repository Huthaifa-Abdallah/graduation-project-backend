using Domain.Entities.Report;

namespace Application.Report.UpdateReportStatus
{
    public record UpdateReportStatusRequest(
        ReportStatus NewStatus,
        string? AdminFeedback
    );
}
