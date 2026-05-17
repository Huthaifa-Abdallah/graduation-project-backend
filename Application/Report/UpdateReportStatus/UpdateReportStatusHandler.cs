using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Report;

namespace Application.Report.UpdateReportStatus
{
    public class UpdateReportStatusHandler
    {
        private readonly IReportRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateReportStatusHandler(IReportRepository repo, IUnitOfWork unitOfWork)
        {
            _repo       = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int reportId, UpdateReportStatusRequest request, CancellationToken ct)
        {
            var report = await _repo.GetByIdAsync(reportId, ct);
            if (report is null)
                throw new NotFoundException(nameof(report), reportId);

            // Business rules: terminal statuses require the admin to explain why
            if (request.NewStatus == ReportStatus.Done && string.IsNullOrWhiteSpace(request.AdminFeedback))
                throw new ValidationException("A feedback message is required when resolving a report.");

            if (request.NewStatus == ReportStatus.Canceled && string.IsNullOrWhiteSpace(request.AdminFeedback))
                throw new ValidationException("A justification is required when canceling a report.");

            switch (request.NewStatus)
            {
                case ReportStatus.InReview:
                    report.MarkInReview();
                    break;
                case ReportStatus.Done:
                    report.MarkDone(request.AdminFeedback);
                    break;
                case ReportStatus.Canceled:
                    report.Cancel(request.AdminFeedback);
                    break;
                case ReportStatus.Waiting:
                    // Allows admin to re-open a ticket if needed
                    report.SetAdminFeedback(request.AdminFeedback);
                    break;
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}

