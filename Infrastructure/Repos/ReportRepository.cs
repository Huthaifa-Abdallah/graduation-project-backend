using Application.Abstractions;
using Domain.Entities.Report;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using DomainReport = Domain.Entities.Report.Report;

namespace Infrastructure.Repos
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _db;

        public ReportRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(DomainReport report, CancellationToken ct)
        {
            await _db.Reports.AddAsync(report, ct);
        }

        public Task<DomainReport?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.Reports
                .Include(r => r.Reporter)
                .Include(r => r.Reason)
                .FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public async Task<(List<DomainReport> Items, int TotalCount)> GetPagedReportsAsync(
            ReportStatus? status,
            ReporterRole? role,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var query = _db.Reports
                .Include(r => r.Reporter)
                .Include(r => r.Reason)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            if (role.HasValue)
                query = query.Where(r => r.ReporterRole == role.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task<List<DomainReport>> GetByReporterAsync(int reporterUserId, CancellationToken ct)
        {
            return await _db.Reports
                .Include(r => r.Reason)
                .Where(r => r.ReporterUserId == reporterUserId)
                .OrderByDescending(r => r.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<int> CountPendingAsync(CancellationToken ct)
        {
            return _db.Reports
                .CountAsync(r => r.Status == ReportStatus.Pending, ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
