using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Report.SubmitReport
{
    public class SubmitReportHandler
    {
        private readonly IReportRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitReportHandler(IReportRepository repo, IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int reporterUserId, SubmitReportRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Reason))
                throw new ValidationException("Report reason is required.");

            if (request.Reason.Length > 1000)
                throw new ValidationException("Report reason must not exceed 1000 characters.");

            // Optionally, we could validate if the TargetId actually exists (Book or Review),
            // but the domain entity creates the report. A more robust implementation would check
            // existence via _bookRepo or _reviewRepo.

            var report = new Domain.Entities.Report.Report(
                reporterUserId: reporterUserId,
                targetType: request.TargetType,
                targetId: request.TargetId,
                reason: request.Reason
            );

            await _repo.AddAsync(report, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
