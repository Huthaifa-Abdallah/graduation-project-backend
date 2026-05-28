using Application.Library.AddToLibrary;
using Application.Library.GetMyLibrary;
using Application.Library.RemoveFromLibrary;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LibraryController : ControllerBase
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

        // POST api/library/{bookId}
        [HttpPost("{bookId}")]
        public async Task<IActionResult> AddToLibrary(
            int bookId,
            [FromQuery] Domain.Entities.UserFavoriteBook.ReadingStatus status,
            [FromServices] AddToLibraryHandler handler,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var request = new AddToLibraryRequest(userId, bookId, status);
            await handler.Handle(request, ct);
            return Ok();
        }

        // GET api/library?status=0&pageNumber=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetMyLibrary(
            [FromQuery] Domain.Entities.UserFavoriteBook.ReadingStatus? status,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromServices] GetMyLibraryHandler handler = null!,
            CancellationToken ct = default)
        {
            var userId = GetCurrentUserId();
            var request = new GetMyLibraryRequest(userId, status, pageNumber, pageSize);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        // DELETE api/library/{bookId}
        [HttpDelete("{bookId}")]
        public async Task<IActionResult> RemoveFromLibrary(
            int bookId,
            [FromServices] RemoveFromLibraryHandler handler,
            CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            await handler.Handle(userId, bookId, ct);
            return NoContent();
        }
    }
}
