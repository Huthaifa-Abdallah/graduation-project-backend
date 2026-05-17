using Domain.Entities.Report;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IReportReasonRepository
    {
        Task<List<ReportReason>> GetActiveByRoleAsync(ReasonAppliesTo role, CancellationToken ct);
        Task<List<ReportReason>> GetAllAsync(CancellationToken ct);
        Task<ReportReason?> GetByIdAsync(int id, CancellationToken ct);
        Task AddAsync(ReportReason reason, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
