using Domain.Entities.Report;

namespace Application.Report.SubmitReport
{
    public record SubmitReportRequest(
        int? ReasonId,
        string? CustomReason,
        string? Description
    );
}
