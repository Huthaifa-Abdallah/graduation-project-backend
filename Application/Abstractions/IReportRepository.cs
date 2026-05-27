using Domain.Entities.Report;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using DomainReport = Domain.Entities.Report.Report;

namespace Application.Abstractions
{
    public interface IReportRepository
    {
        Task AddAsync(DomainReport report, CancellationToken ct);
        Task<DomainReport?> GetByIdAsync(int id, CancellationToken ct);
        Task<(List<DomainReport> Items, int TotalCount)> GetPagedReportsAsync(
            ReportStatus? status,
            ReporterRole? role,
            int pageNumber,
            int pageSize,
            CancellationToken ct);
        Task<List<DomainReport>> GetByReporterAsync(int reporterUserId, CancellationToken ct);
        Task<int> CountPendingAsync(CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
