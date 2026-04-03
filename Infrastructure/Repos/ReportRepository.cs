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
                .FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public async Task<(List<DomainReport> Items, int TotalCount)> GetPagedReportsAsync(ReportStatus? status, int pageNumber, int pageSize, CancellationToken ct)
        {
            var query = _db.Reports
                .Include(r => r.Reporter)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(r => r.Status == status.Value);
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
