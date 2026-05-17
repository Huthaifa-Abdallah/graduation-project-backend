using Application.Abstractions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Report.GetMyReports
{
    public class GetMyReportsHandler
    {
        private readonly IReportRepository _repo;

        public GetMyReportsHandler(IReportRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<MyReportDto>> Handle(int reporterUserId, CancellationToken ct)
        {
            var reports = await _repo.GetByReporterAsync(reporterUserId, ct);

            return reports.Select(r => new MyReportDto(
                Id:            r.Id,
                Reason:        r.Reason?.Label,
                CustomReason:  r.CustomReason,
                Description:   r.Description,
                Status:        r.Status.ToString(),
                AdminFeedback: r.AdminFeedback,
                SubmittedAt:   r.CreatedAt,
                UpdatedAt:     r.UpdatedAt
            )).ToList();
        }
    }
}
