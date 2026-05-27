using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Notification;
using Domain.Entities.Report;

using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Report.UpdateReportStatus
{
    public class UpdateReportStatusHandler
    {
        private readonly IReportRepository _repo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationRepository _notificationRepo;

        public UpdateReportStatusHandler(
            IReportRepository repo,
            INotificationRepository notificationRepo,
            IUnitOfWork unitOfWork)
        {
            _repo             = repo;
            _notificationRepo = notificationRepo;
            _unitOfWork       = unitOfWork;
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
                case ReportStatus.Pending:
                    // Allows admin to re-open a ticket if needed
                    report.SetAdminFeedback(request.AdminFeedback);
                    break;
            }

            await _unitOfWork.SaveChangesAsync(ct);

            // Send notification to the reporter when the report is resolved or canceled
            if (request.NewStatus == ReportStatus.Done || request.NewStatus == ReportStatus.Canceled)
            {
                var isResolved = request.NewStatus == ReportStatus.Done;

                var notificationType = isResolved
                    ? NotificationType.ReportResolved
                    : NotificationType.ReportCanceled;

                var title = isResolved
                    ? "Report Resolved ✅"
                    : "Report Canceled";

                var message = isResolved
                    ? $"Your report has been resolved. Feedback: {request.AdminFeedback}"
                    : $"Your report has been canceled. Reason: {request.AdminFeedback}";

                var notification = new NotificationEntity(
                    report.ReporterUserId, notificationType, title, message);

                await _notificationRepo.AddAsync(notification, ct);
                await _unitOfWork.SaveChangesAsync(ct);
            }
        }
    }
}

