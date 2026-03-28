using Application.ReadingSession.GetMySessions;
using Application.ReadingSession.GetSessionByBook;
using Application.ReadingSession.StartSession;
using Application.ReadingSession.UpdateProgress;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/reading-sessions")]
    [Authorize]
    public class ReadingSessionsController : ControllerBase
    {
        // Helper: extract UserId from JWT token
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)
                           ?? User.FindFirst("sub");

            if (userIdClaim is null)
                throw new System.UnauthorizedAccessException("User ID not found in token.");

            return int.Parse(userIdClaim.Value);
        }

        // POST api/reading-sessions/{bookId}/start
        [HttpPost("{bookId}/start")]
        public async Task<IActionResult> StartSession(
            int bookId,
            [FromServices] StartReadingSessionHandler handler,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var result = await handler.Handle(userId, bookId, ct);
            return Ok(result);
        }

        // PUT api/reading-sessions/{bookId}/progress
        [HttpPut("{bookId}/progress")]
        public async Task<IActionResult> UpdateProgress(
            int bookId,
            [FromBody] UpdateProgressRequest request,
            [FromServices] UpdateProgressHandler handler,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var result = await handler.Handle(userId, bookId, request, ct);
            return Ok(result);
        }

        // GET api/reading-sessions/{bookId}
        [HttpGet("{bookId}")]
        public async Task<IActionResult> GetSessionByBook(
            int bookId,
            [FromServices] GetSessionByBookHandler handler,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var result = await handler.Handle(userId, bookId, ct);

            if (result is null)
                return NotFound(new { message = "No reading session found for this book." });

            return Ok(result);
        }

        // GET api/reading-sessions?pageNumber=1&pageSize=10&completed=false
        [HttpGet]
        public async Task<IActionResult> GetMySessions(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool? completed = null,
            [FromServices] GetMySessionsHandler handler = null!,
            CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var request = new GetMySessionsRequest(userId, pageNumber, pageSize, completed);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }
    }
}
