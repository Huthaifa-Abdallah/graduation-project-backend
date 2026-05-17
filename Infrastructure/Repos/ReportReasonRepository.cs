using Application.Abstractions;
using Domain.Entities.Report;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Repos
{
    public class ReportReasonRepository : IReportReasonRepository
    {
        private readonly ApplicationDbContext _db;

        public ReportReasonRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<List<ReportReason>> GetActiveByRoleAsync(ReasonAppliesTo role, CancellationToken ct)
        {
            return await _db.ReportReasons
                .Where(r => r.IsActive &&
                            (r.AppliesTo == role || r.AppliesTo == ReasonAppliesTo.Both))
                .OrderBy(r => r.Label == "Other" ? 1 : 0) // Other always last
                .ThenByDescending(r => r.CreatedAt)       // Newest first
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<ReportReason>> GetAllAsync(CancellationToken ct)
        {
            return await _db.ReportReasons
                .OrderBy(r => r.Label == "Other" ? 1 : 0) // Other always last
                .ThenByDescending(r => r.CreatedAt)       // Newest first
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<ReportReason?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.ReportReasons.FirstOrDefaultAsync(r => r.Id == id, ct);
        }

        public async Task AddAsync(ReportReason reason, CancellationToken ct)
        {
            await _db.ReportReasons.AddAsync(reason, ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}
