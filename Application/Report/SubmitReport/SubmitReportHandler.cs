using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Report;

namespace Application.Report.SubmitReport
{
    public class SubmitReportHandler
    {
        private readonly IReportRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitReportHandler(IReportRepository repo, IUnitOfWork unitOfWork)
        {
            _repo        = repo;
            _unitOfWork  = unitOfWork;
        }

        /// <param name="reporterUserId">Extracted from JWT in the controller.</param>
        /// <param name="userRole">The JWT role claim ("Reader" or "Author") — used to set ReporterRole.</param>
        public async Task Handle(int reporterUserId, string userRole, SubmitReportRequest request, CancellationToken ct)
        {
            if (request.ReasonId is null && string.IsNullOrWhiteSpace(request.CustomReason))
                throw new ValidationException("Either a ReasonId or a CustomReason is required.");

            // Detect reporter role from JWT claim
            var reporterRole = userRole.Equals("Author", StringComparison.OrdinalIgnoreCase)
                ? ReporterRole.Author
                : ReporterRole.Reader;

            var report = new Domain.Entities.Report.Report(
                reporterUserId: reporterUserId,
                reporterRole:   reporterRole,
                reasonId:       request.ReasonId,
                customReason:   request.CustomReason,
                description:    request.Description
            );

            await _repo.AddAsync(report, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
