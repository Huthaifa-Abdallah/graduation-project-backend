using Application.Report.GetMyReports;
using Application.Report.GetReportReasons;
using Application.Report.GetReportById;
using Application.Report.GetReports;
using Application.Report.SubmitReport;
using Application.Report.UpdateReportStatus;
using Application.Admin.ReportReasons;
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
        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim is null || !int.TryParse(claim.Value, out var id))
                throw new UnauthorizedAccessException("Valid user identifier not found in token.");
            return id;
        }

        private string GetUserRole()
        {
            return User.FindFirst(ClaimTypes.Role)?.Value
                ?? User.FindFirst("role")?.Value
                ?? "Reader";
        }

        // ─────────────────────────────────────────────
        // PUBLIC — Authenticated users (Reader & Author)
        // ─────────────────────────────────────────────

        /// <summary>
        /// Get the report-reason dropdown list filtered to the caller's role (Reader or Author).
        /// </summary>
        [Authorize(Roles = "Reader,Author")]
        [HttpGet("reasons")]
        public async Task<IActionResult> GetReasons(
            [FromServices] GetReportReasonsHandler handler,
            CancellationToken ct)
        {
            var role = GetUserRole();
            var reasons = await handler.Handle(role, ct);
            return Ok(reasons);
        }

        /// <summary>
        /// Submit a new report ticket. ReasonId from the dropdown OR CustomReason must be provided.
        /// </summary>
        [Authorize(Roles = "Reader,Author")]
        [HttpPost]
        public async Task<IActionResult> SubmitReport(
            [FromServices] SubmitReportHandler handler,
            [FromBody] SubmitReportRequest request,
            CancellationToken ct)
        {
            var userId = GetUserId();
            var role   = GetUserRole();
            await handler.Handle(userId, role, request, ct);
            return Ok(new { Message = "Report submitted successfully." });
        }

        /// <summary>
        /// View all of my submitted reports with current status and admin feedback.
        /// </summary>
        [Authorize(Roles = "Reader,Author")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyReports(
            [FromServices] GetMyReportsHandler handler,
            CancellationToken ct)
        {
            var userId = GetUserId();
            var result = await handler.Handle(userId, ct);
            return Ok(result);
        }

        // ─────────────────────────────────────────────
        // ADMIN — Manage tickets
        // ─────────────────────────────────────────────

        /// <summary>
        /// Get all reports with optional filters: status, reporterRole.
        /// </summary>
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

        /// <summary>
        /// Get a single report ticket in full detail (admin view).
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetReportById(
            int id,
            [FromServices] GetReportByIdHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(id, ct);
            return Ok(result);
        }

        /// <summary>
        /// Update a report's status and optionally leave feedback for the reporter.
        /// Status values: 0=Waiting, 1=InReview, 2=Done, 3=Canceled
        /// IMPORTANT: AdminFeedback is REQUIRED when setting status to Done or Canceled.
        /// </summary>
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

        // ─────────────────────────────────────────────
        // ADMIN — Manage Reasons
        // ─────────────────────────────────────────────

        /// <summary>Get all reasons (admin view — includes inactive and system-default flags).</summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("reasons/admin")]
        public async Task<IActionResult> GetAllReasons(
            [FromServices] GetAllReasonsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        /// <summary>Add a new custom report reason. AppliesTo: 0=Reader, 1=Author, 2=Both</summary>
        [Authorize(Roles = "Admin")]
        [HttpPost("reasons")]
        public async Task<IActionResult> AddReason(
            [FromServices] AddReasonHandler handler,
            [FromBody] AddReasonRequest request,
            CancellationToken ct)
        {
            var result = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetAllReasons), result);
        }

        /// <summary>Edit an existing report reason.</summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("reasons/{id:int}")]
        public async Task<IActionResult> EditReason(
            int id,
            [FromServices] EditReasonHandler handler,
            [FromBody] EditReasonRequest request,
            CancellationToken ct)
        {
            var result = await handler.Handle(id, request, ct);
            return Ok(result);
        }

        /// <summary>Soft-delete a reason (deactivates it). System-default reasons cannot be deleted.</summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete("reasons/{id:int}")]
        public async Task<IActionResult> DeleteReason(
            int id,
            [FromServices] DeleteReasonHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return Ok(new { Message = "Reason deactivated successfully." });
        }

        /// <summary>Toggle a reason active/inactive.</summary>
        [Authorize(Roles = "Admin")]
        [HttpPatch("reasons/{id:int}/toggle")]
        public async Task<IActionResult> ToggleReason(
            int id,
            [FromServices] ToggleReasonHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(id, ct);
            return Ok(result);
        }
    }
}
