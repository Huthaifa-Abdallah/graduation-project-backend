using Application.Quote.AddQuote;
using Application.Quote.DeleteQuote;
using Application.Quote.GetBookQuotes;
using Application.Quote.GetMyQuotes;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotesController : ControllerBase
    {
        // POST api/quotes
        [HttpPost]
        public async Task<IActionResult> AddQuote(
            [FromBody] AddQuoteRequest request,
            [FromServices] AddQuoteHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetBookQuotes), new { bookId = result.BookId }, result);
        }

        // GET api/quotes/book/5
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetBookQuotes(
            int bookId,
            [FromServices] GetBookQuotesHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(bookId, ct);
            return Ok(result);
        }

        // GET api/quotes/my/3
        [HttpGet("my/{readerProfileId}")]
        public async Task<IActionResult> GetMyQuotes(
            int readerProfileId,
            [FromServices] GetMyQuotesHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(readerProfileId, ct);
            return Ok(result);
        }

        // DELETE api/quotes/7?readerProfileId=3
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuote(
            int id,
            [FromQuery] int readerProfileId,
            [FromServices] DeleteQuoteHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, readerProfileId, ct);
            return NoContent();
        }
    }
}
