using Application.PublisherRequest.GetAllRequests;
using Application.PublisherRequest.ReviewRequest;
using Application.PublisherRequest.SubmitRequest;
using Application.PublisherRequest.SubmitModification;
using Application.PublisherRequest.SubmitRemoval;
using Application.PublisherRequest.GetMyRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublisherRequestsController : ControllerBase
    {
        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (claim is null || !int.TryParse(claim.Value, out var id))
                throw new System.UnauthorizedAccessException("Valid user identifier not found in token.");
            return id;
        }

        // ─────────────────────────────────────────────
        // AUTHOR — Submit a new book publishing request
        // ─────────────────────────────────────────────

        /// <summary>
        /// Submit a new book publishing request.
        /// Author details (name, profile ID) are automatically transferred from the JWT token.
        /// Required fields: Title, Isbn, Summary, EpubFileUrl, CategoryId, TotalPages, Price, RequestMessage.
        /// </summary>
        [Authorize(Roles = "Author")]
        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] SubmitPublisherRequestRequest request,
            [FromServices] SubmitPublisherRequestHandler handler,
            CancellationToken ct)
        {
            var userId = GetUserId();
            var result = await handler.Handle(userId, request, ct);
            return CreatedAtAction(nameof(GetMyRequests), new { }, result);
        }

        // ─────────────────────────────────────────────
        // AUTHOR — View my own submitted requests
        // ─────────────────────────────────────────────

        /// <summary>
        /// Get all publishing requests submitted by the currently authenticated author,
        /// including full book metadata and admin feedback.
        /// </summary>
        [Authorize(Roles = "Author")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyRequests(
            [FromServices] GetMyRequestsHandler handler,
            CancellationToken ct)
        {
            var userId = GetUserId();
            var result = await handler.Handle(userId, ct);
            return Ok(result);
        }

        // ─────────────────────────────────────────────
        // ADMIN — View all requests
        // ─────────────────────────────────────────────

        /// <summary>
        /// Get all submitted publishing requests (admin view).
        /// Includes full book metadata and author name.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllPublisherRequestsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        // ─────────────────────────────────────────────
        // ADMIN — Approve or Reject a request
        // ─────────────────────────────────────────────

        /// <summary>
        /// Approve or reject a pending publishing request.
        /// - AdminNotes (feedback) is MANDATORY when IsApproved = false.
        /// - Once reviewed, the status cannot be changed again.
        /// - If approved (NewBook), the book is automatically created and published.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/review")]
        public async Task<IActionResult> Review(
            int id,
            [FromBody] ReviewPublisherRequestRequest request,
            [FromServices] ReviewPublisherRequestHandler handler,
            CancellationToken ct)
        {
            var adminId = GetUserId();
            var reviewRequest = request with { AdminId = adminId };
            await handler.Handle(id, reviewRequest, ct);
            return NoContent();
        }

        // ─────────────────────────────────────────────
        // AUTHOR — Other request types
        // ─────────────────────────────────────────────

        [Authorize(Roles = "Author")]
        [HttpPost("modify")]
        public async Task<IActionResult> SubmitModification(
            [FromBody] SubmitModificationRequest request,
            [FromServices] SubmitModificationHandler handler,
            CancellationToken ct)
        {
            var userId = GetUserId();
            await handler.Handle(userId, request, ct);
            return Ok(new { Message = "Modification request submitted successfully." });
        }

        [Authorize(Roles = "Author")]
        [HttpPost("remove")]
        public async Task<IActionResult> SubmitRemoval(
            [FromBody] SubmitRemovalRequest request,
            [FromServices] SubmitRemovalHandler handler,
            CancellationToken ct)
        {
            var userId = GetUserId();
            await handler.Handle(userId, request, ct);
            return Ok(new { Message = "Removal request submitted successfully." });
        }
    }
}
