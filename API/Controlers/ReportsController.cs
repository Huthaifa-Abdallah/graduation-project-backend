using Application.Report.GetReports;
using Application.Report.SubmitReport;
using Application.Report.UpdateReportStatus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SubmitReport(
            [FromServices] SubmitReportHandler handler,
            [FromBody] SubmitReportRequest request,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            await handler.Handle(userId, request, ct);
            return Ok(new { Message = "Report successfully submitted." });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetReports(
            [FromServices] GetReportsHandler handler,
            [FromQuery] GetReportsRequest request,
            CancellationToken ct)
        {
            var reports = await handler.Handle(request, ct);
            return Ok(reports);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateReportStatus(
            int id,
            [FromServices] UpdateReportStatusHandler handler,
            [FromBody] UpdateReportStatusRequest request,
            CancellationToken ct)
        {
            await handler.Handle(id, request, ct);
            return Ok(new { Message = "Report status updated successfully." });
        }
    }
}
