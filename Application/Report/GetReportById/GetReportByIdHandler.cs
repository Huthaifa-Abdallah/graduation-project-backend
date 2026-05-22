using Application.Abstractions;
using Application.Exceptions;
using Application.Report.GetReports;

namespace Application.Report.GetReportById
{
    public class GetReportByIdHandler
    {
        private readonly IReportRepository _repo;

        public GetReportByIdHandler(IReportRepository repo)
        {
            _repo = repo;
        }

        public async Task<ReportDto> Handle(int reportId, CancellationToken ct)
        {
            var r = await _repo.GetByIdAsync(reportId, ct)
                ?? throw new NotFoundException("Report", reportId);

            return new ReportDto(
                Id:            r.Id,
                ReporterId:    r.ReporterUserId,
                ReporterName:  $"{r.Reporter.FirstName} {r.Reporter.LastName}".Trim(),
                ReporterRole:  r.ReporterRole.ToString(),
                Reason:        r.Reason?.Label,
                CustomReason:  r.CustomReason,
                Description:   r.Description,
                Status:        r.Status.ToString(),
                AdminFeedback: r.AdminFeedback,
                CreatedAt:     r.CreatedAt,
                UpdatedAt:     r.UpdatedAt
            );
        }
    }
}
