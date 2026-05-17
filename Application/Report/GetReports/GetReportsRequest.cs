using Domain.Entities.Report;

namespace Application.Report.GetReports
{
    public record GetReportsRequest(
        ReportStatus?      FilterByStatus     = null,
        ReporterRole?      FilterByRole       = null,
        int                PageNumber         = 1,
        int                PageSize           = 10
    );
}
