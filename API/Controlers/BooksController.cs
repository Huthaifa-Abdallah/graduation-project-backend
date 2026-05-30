using Application.Book.CreateBook;
using Application.Book.GetBooks;
using Application.Book.GetBookById;
using Application.Book.UpdateBook;
using Application.Book.PublishBook;
using Application.Book.UnpublishBook;
using Application.Book.DeleteBook;
using Application.Book.HomePage;
using Application.Book.SearchBooks;
using Application.Library.BuyBook;
using Application.Library.BuyBookWithTokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateBook(
            [FromBody] CreateBookRequest request,
            [FromServices] CreateBookHandler handler,
            CancellationToken ct)
        {
            var response = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetBookById), new { id = response.BookId }, response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetBooks(
            [FromQuery] GetBooksRequest request,
            [FromServices] GetBooksHandler handler,
            CancellationToken ct)
        {
            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
                if (claim != null && int.TryParse(claim.Value, out var parsedId))
                {
                    currentUserId = parsedId;
                }
            }

            var result = await handler.Handle(request, currentUserId, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookById(
            int id,
            [FromQuery] bool incrementViewCount,
            [FromQuery] bool includeUnpublished,
            [FromServices] GetBookByIdHandler handler,
            CancellationToken ct)
        {
            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
                if (claim != null && int.TryParse(claim.Value, out var parsedId))
                {
                    currentUserId = parsedId;
                }
            }

            var book = await handler.Handle(id, incrementViewCount, includeUnpublished, currentUserId, ct);
            return Ok(book);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBook(
            int id,
            [FromBody] UpdateBookRequest request,
            [FromServices] UpdateBookHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, request, ct);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/publish")]
        public async Task<IActionResult> PublishBook(
            int id,
            [FromServices] PublishBookHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/unpublish")]
        public async Task<IActionResult> UnpublishBook(
            int id,
            [FromServices] UnpublishBookHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(
            int id,
            [FromServices] DeleteBookHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return NoContent();
        }

        /// <summary>
        /// Advanced book search.
        /// GET /api/books/search?searchTerm=clean+architecture&pageNumber=1&pageSize=10
        /// </summary>
        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchBooks(
            [FromQuery] SearchBooksRequest request,
            [FromServices] SearchBooksHandler handler,
            CancellationToken ct)
        {
            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
                if (claim != null && int.TryParse(claim.Value, out var parsedId))
                {
                    currentUserId = parsedId;
                }
            }

            var result = await handler.Handle(request, currentUserId, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("home")]
        public async Task<IActionResult> GetHomePage([FromServices] GetHomePageHandler handler, CancellationToken ct)
        {
            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
                if (claim != null && int.TryParse(claim.Value, out var parsedId))
                {
                    currentUserId = parsedId;
                }
            }

            var result = await handler.Handle(currentUserId, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("{id}/buyUSD")]
        public async Task<IActionResult> BuyBookUSD(
            int id,
            [FromServices] BuyBookHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var request = new BuyBookRequest(userId, id);
            await handler.Handle(request, ct);
            return Ok(new { Message = "Book purchased successfully and added to wishlist." });
        }

        [Authorize]
        [HttpPost("{id}/buyTokens")]
        public async Task<IActionResult> BuyBookTokens(
            int id,
            [FromServices] BuyBookWithTokensHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var request = new BuyBookWithTokensRequest(userId, id);
            await handler.Handle(request, ct);
            return Ok(new { Message = "Book purchased successfully using tokens." });
        }
    }
}