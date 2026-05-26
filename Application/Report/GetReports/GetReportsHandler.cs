using Application.Abstractions;
using Application.Book.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Report.GetReports
{
    public class GetReportsHandler
    {
        private readonly IReportRepository _repo;

        public GetReportsHandler(IReportRepository repo)
        {
            _repo = repo;
        }

        public async Task<PagedResponse<ReportDto>> Handle(GetReportsRequest request, CancellationToken ct)
        {
            var (items, totalCount) = await _repo.GetPagedReportsAsync(
                request.FilterByStatus,
                request.FilterByRole,
                request.PageNumber,
                request.PageSize,
                ct
            );

            var dtos = items.Select(r => new ReportDto(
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
            )).ToList();

            return new PagedResponse<ReportDto>(dtos, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
