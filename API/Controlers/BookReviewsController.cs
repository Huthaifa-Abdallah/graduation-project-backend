using Application.Review.Common;
using Application.Review.DeleteBookReview;
using Application.Review.GetBookReviews;
using Application.Review.GetMyBookReview;
using Application.Review.UpsertReview;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/books/{bookId}/reviews")]
    public class BookReviewsController : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public class UpsertReviewDto
        {
            public decimal Rating { get; set; }
            public string? ReviewText { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> UpsertReview(
            [FromRoute] int bookId,
            [FromBody] UpsertReviewDto dto,
            [FromServices] UpsertBookReviewHandler handler,
            CancellationToken ct)
        {
            var request = new UpsertBookReviewRequest(UserId, bookId, dto.Rating, dto.ReviewText);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetReviews(
            [FromRoute] int bookId,
            [FromServices] GetBookReviewsHandler handler,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            var request = new GetBookReviewsRequest(bookId, pageNumber, pageSize);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyReview(
            [FromRoute] int bookId,
            [FromServices] GetMyBookReviewHandler handler,
            CancellationToken ct)
        {
            var request = new GetMyBookReviewRequest(UserId, bookId);
            var result = await handler.Handle(request, ct);
            
            if (result == null)
                return NotFound(new { message = "You haven't reviewed this book yet." });

            return Ok(result);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteReview(
            [FromRoute] int bookId,
            [FromServices] DeleteBookReviewHandler handler,
            CancellationToken ct)
        {
            var request = new DeleteBookReviewRequest(UserId, bookId);
            await handler.Handle(request, ct);
            return NoContent();
        }
    }
}
