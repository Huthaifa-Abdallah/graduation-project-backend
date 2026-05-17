using Application.Abstractions;
using Domain.Entities.Report;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Report.GetReportReasons
{
    /// <summary>Returns active reasons for the frontend dropdown, filtered by the reporter's role.</summary>
    public class GetReportReasonsHandler
    {
        private readonly IReportReasonRepository _repo;

        public GetReportReasonsHandler(IReportReasonRepository repo)
        {
            _repo = repo;
        }

        /// <param name="role">"Reader" or "Author" — passed from the JWT role in the controller.</param>
        public async Task<List<ReportReasonDto>> Handle(string role, CancellationToken ct)
        {
            var appliesTo = role.Equals("Author", StringComparison.OrdinalIgnoreCase)
                ? ReasonAppliesTo.Author
                : ReasonAppliesTo.Reader;

            var reasons = await _repo.GetActiveByRoleAsync(appliesTo, ct);

            return reasons.Select(r => new ReportReasonDto(r.Id, r.Label, r.AppliesTo.ToString()))
                          .ToList();
        }
    }
}
