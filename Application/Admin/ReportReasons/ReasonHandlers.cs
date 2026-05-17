using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Report;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.ReportReasons
{
    public class GetAllReasonsHandler
    {
        private readonly IReportReasonRepository _repo;
        public GetAllReasonsHandler(IReportReasonRepository repo) => _repo = repo;

        public async Task<List<ReasonAdminDto>> Handle(CancellationToken ct)
        {
            var reasons = await _repo.GetAllAsync(ct);
            return reasons.Select(Map).ToList();
        }

        internal static ReasonAdminDto Map(ReportReason r) =>
            new(r.Id, r.Label, r.AppliesTo.ToString(), r.IsActive, r.IsSystemDefault);
    }

    public class AddReasonHandler
    {
        private readonly IReportReasonRepository _repo;
        public AddReasonHandler(IReportReasonRepository repo) => _repo = repo;

        public async Task<ReasonAdminDto> Handle(AddReasonRequest request, CancellationToken ct)
        {
            var reason = new ReportReason(request.Label, request.AppliesTo);
            await _repo.AddAsync(reason, ct);
            await _repo.SaveChangesAsync(ct);
            return GetAllReasonsHandler.Map(reason);
        }
    }

    public class EditReasonHandler
    {
        private readonly IReportReasonRepository _repo;
        public EditReasonHandler(IReportReasonRepository repo) => _repo = repo;

        public async Task<ReasonAdminDto> Handle(int id, EditReasonRequest request, CancellationToken ct)
        {
            var reason = await _repo.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(ReportReason), id);

            reason.Update(request.Label, request.AppliesTo);
            await _repo.SaveChangesAsync(ct);
            return GetAllReasonsHandler.Map(reason);
        }
    }

    public class DeleteReasonHandler
    {
        private readonly IReportReasonRepository _repo;
        public DeleteReasonHandler(IReportReasonRepository repo) => _repo = repo;

        public async Task Handle(int id, CancellationToken ct)
        {
            var reason = await _repo.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(ReportReason), id);

            if (reason.IsSystemDefault)
                throw new ValidationException("System-default reasons cannot be deleted.");

            // Mark inactive instead of hard-delete to preserve FK integrity
            reason.Deactivate();
            await _repo.SaveChangesAsync(ct);
        }
    }

    public class ToggleReasonHandler
    {
        private readonly IReportReasonRepository _repo;
        public ToggleReasonHandler(IReportReasonRepository repo) => _repo = repo;

        public async Task<ReasonAdminDto> Handle(int id, CancellationToken ct)
        {
            var reason = await _repo.GetByIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(ReportReason), id);

            if (reason.IsActive) reason.Deactivate();
            else reason.Activate();

            await _repo.SaveChangesAsync(ct);
            return GetAllReasonsHandler.Map(reason);
        }
    }
}
