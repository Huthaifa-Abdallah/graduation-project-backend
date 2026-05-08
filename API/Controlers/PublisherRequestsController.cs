using Application.PublisherRequest.GetAllRequests;
using Application.PublisherRequest.ReviewRequest;
using Application.PublisherRequest.SubmitRequest;
using Application.PublisherRequest.SubmitModification;
using Application.PublisherRequest.SubmitRemoval;
using Application.PublisherRequest.SubmitInquiry;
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
        // POST api/publisherrequests
        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] SubmitPublisherRequestRequest request,
            [FromServices] SubmitPublisherRequestHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetAll), new { }, result);
        }

        // GET api/publisherrequests  (admin only)
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllPublisherRequestsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        // PUT api/publisherrequests/3/review  (admin only)
        [HttpPut("{id}/review")]
        public async Task<IActionResult> Review(
            int id,
            [FromBody] ReviewPublisherRequestRequest request,
            [FromServices] ReviewPublisherRequestHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, request, ct);
            return NoContent();
        }

        [Authorize(Roles = "Author")]
        [HttpPost("modify")]
        public async Task<IActionResult> SubmitModification(
            [FromBody] SubmitModificationRequest request,
            [FromServices] SubmitModificationHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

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
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            await handler.Handle(userId, request, ct);
            return Ok(new { Message = "Removal request submitted successfully." });
        }

        [Authorize(Roles = "Author")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyRequests(
            [FromServices] GetMyRequestsHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var result = await handler.Handle(userId, ct);
            return Ok(result);
        }

        [Authorize(Roles = "Author")]
        [HttpPost("inquiry")]
        public async Task<IActionResult> SubmitInquiry(
            [FromBody] SubmitInquiryRequest request,
            [FromServices] SubmitInquiryHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            await handler.Handle(userId, request, ct);
            return Ok(new { Message = "Inquiry submitted successfully." });
        }
    }
}
