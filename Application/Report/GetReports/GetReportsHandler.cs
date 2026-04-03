using Application.Abstractions;
using Application.Book.Common; // Using PagedResponse from Book.Common for consistency, or we could create a shared one.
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
                request.PageNumber,
                request.PageSize,
                ct
            );

            var dtos = items.Select(r => new ReportDto(
                Id: r.Id,
                ReporterName: $"{r.Reporter.FirstName} {r.Reporter.LastName}".Trim(),
                Reason: r.Reason,
                TargetType: r.TargetType,
                TargetId: r.TargetId,
                Status: r.Status,
                CreatedAt: r.CreatedAt,
                AdminNote: r.AdminNote
            )).ToList();

            return new PagedResponse<ReportDto>(dtos, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
