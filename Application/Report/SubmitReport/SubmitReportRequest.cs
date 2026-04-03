using Domain.Entities.Report;

namespace Application.Report.SubmitReport
{
    public record SubmitReportRequest(
        ReportTargetType TargetType,
        int TargetId,
        string Reason
    );
}
