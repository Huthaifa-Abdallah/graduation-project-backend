using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Report;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Report.UpdateReportStatus
{
    public class UpdateReportStatusHandler
    {
        private readonly IReportRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateReportStatusHandler(IReportRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int reportId, UpdateReportStatusRequest request, CancellationToken ct)
        {
            var report = await _repo.GetByIdAsync(reportId, ct);

            if (report is null)
                throw new NotFoundException(nameof(report), reportId);

            switch (request.NewStatus)
            {
                case ReportStatus.Resolved:
                    report.Resolve(request.AdminNote);
                    break;
                case ReportStatus.Rejected:
                    report.Reject(request.AdminNote);
                    break;
                case ReportStatus.Reviewed:
                    report.MarkAsReviewed();
                    break;
                case ReportStatus.Pending:
                    break;
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
