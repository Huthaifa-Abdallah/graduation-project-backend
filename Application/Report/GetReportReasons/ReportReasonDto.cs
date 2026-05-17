using Domain.Entities.Report;
using System;

namespace Application.Report.GetReportReasons
{
    public record ReportReasonDto(
        int Id,
        string Label,
        string AppliesTo
    );
}
