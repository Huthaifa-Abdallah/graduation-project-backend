using Application.Abstractions;
using Application.Quote.AddQuote;
using Application.Quote.DeleteQuote;
using Application.Quote.GetBookQuotes;
using Application.Quote.GetMyQuotes;
using Application.Quote.VoteOnQuote;
using Application.Quote.GetQuotes;
using Application.Quote.GetAuthorQuotes;
using Application.Quote.GetAuthorQuotesStats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuotesController : ControllerBase
    {
        public class CreateQuoteDto
        {
            public int BookId { get; set; }
            public string Content { get; set; } = string.Empty;
            public int PageNumber { get; set; }
            public bool IsPublic { get; set; } = true;
        }

        public class QuoteVoteDto
        {
            public byte VoteType { get; set; }
        }

        // GET api/quotes
        [HttpGet]
        public async Task<IActionResult> GetQuotes(
            [FromQuery] int? bookId,
            [FromQuery] int? categoryId,
            [FromQuery] int? readerUserId,
            [FromQuery] DateTime? date,
            [FromQuery] string? sortBy,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromServices] GetQuotesHandler handler = null!,
            CancellationToken ct = default)
        {
            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var claim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
                if (claim != null && int.TryParse(claim.Value, out var id))
                {
                    currentUserId = id;
                }
            }

            var request = new GetQuotesRequest(bookId, categoryId, readerUserId, date, sortBy, pageNumber, pageSize, currentUserId);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        // POST api/quotes
        [Authorize(Roles = "Reader")]
        [HttpPost]
        public async Task<IActionResult> AddQuote(
            [FromBody] CreateQuoteDto dto,
            [FromServices] AddQuoteHandler handler,
            [FromServices] IReaderProfileRepository readerRepo,
            CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var reader = await readerRepo.GetByUserIdAsync(userId, ct);
            if (reader == null)
                return Unauthorized("Reader profile not found.");

            var request = new AddQuoteRequest(reader.Id, dto.BookId, dto.Content, dto.PageNumber, dto.IsPublic);
            var result = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetBookQuotes), new { bookId = result.BookId }, result);
        }

        // GET api/quotes/book/5
        [AllowAnonymous]
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetBookQuotes(
            int bookId,
            [FromServices] GetBookQuotesHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(bookId, ct);
            return Ok(result);
        }

        // GET api/quotes/my
        [Authorize(Roles = "Reader")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyQuotes(
            [FromServices] GetMyQuotesHandler handler,
            [FromServices] IReaderProfileRepository readerRepo,
            CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var reader = await readerRepo.GetByUserIdAsync(userId, ct);
            if (reader == null)
                return Unauthorized("Reader profile not found.");

            var result = await handler.Handle(reader.Id, ct);
            return Ok(result);
        }

        // DELETE api/quotes/7
        [Authorize(Roles = "Reader")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuote(
            int id,
            [FromServices] DeleteQuoteHandler handler,
            [FromServices] IReaderProfileRepository readerRepo,
            CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var reader = await readerRepo.GetByUserIdAsync(userId, ct);
            if (reader == null)
                return Unauthorized("Reader profile not found.");

            await handler.Handle(id, reader.Id, ct);
            return NoContent();
        }

        // POST api/quotes/{quoteId}/vote
        [Authorize(Roles = "Reader")]
        [HttpPost("{quoteId}/vote")]
        public async Task<IActionResult> VoteOnQuote(
            int quoteId,
            [FromBody] QuoteVoteDto dto,
            [FromServices] VoteOnQuoteHandler handler,
            CancellationToken ct)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var request = new VoteOnQuoteRequest(userId, quoteId, dto.VoteType);
            await handler.Handle(request, ct);
            return NoContent();
        }

        // GET api/quotes/author
        [Authorize(Roles = "Author")]
        [HttpGet("author")]
        public async Task<IActionResult> GetAuthorQuotes(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromServices] GetAuthorQuotesHandler handler = null!,
            [FromServices] IAuthorProfileRepository authorRepo = null!,
            CancellationToken ct = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var author = await authorRepo.GetByUserIdAsync(userId, ct);
            if (author == null)
                return Unauthorized("Author profile not found.");

            var request = new GetAuthorQuotesRequest(author.Id, pageNumber, pageSize);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        // GET api/quotes/author/stats
        [Authorize(Roles = "Author")]
        [HttpGet("author/stats")]
        public async Task<IActionResult> GetAuthorQuotesStats(
            [FromServices] GetAuthorQuotesStatsHandler handler = null!,
            [FromServices] IAuthorProfileRepository authorRepo = null!,
            CancellationToken ct = default)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var author = await authorRepo.GetByUserIdAsync(userId, ct);
            if (author == null)
                return Unauthorized("Author profile not found.");

            var result = await handler.Handle(author.Id, ct);
            return Ok(result);
        }
    }
}
