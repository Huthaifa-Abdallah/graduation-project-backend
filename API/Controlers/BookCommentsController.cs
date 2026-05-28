using Application.BookComment.DeleteComment;
using Application.BookComment.EditComment;
using Application.BookComment.GetBookComments;
using Application.BookComment.SubmitComment;
using Application.BookComment.VoteOnComment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/books/{bookId}/comments")]
    public class BookCommentsController : ControllerBase
    {
        private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public class SubmitCommentDto
        {
            public string Body { get; set; } = string.Empty;
            public bool IsSpoiler { get; set; } = false;
        }

        public class VoteDto
        {
            public byte VoteType { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetComments(
            [FromRoute] int bookId,
            [FromServices] GetBookCommentsHandler handler,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken ct = default)
        {
            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            }

            var request = new GetBookCommentsRequest(bookId, currentUserId, pageNumber, pageSize);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        [Authorize(Roles = "Reader")]
        [HttpPost]
        public async Task<IActionResult> SubmitComment(
            [FromRoute] int bookId,
            [FromBody] SubmitCommentDto dto,
            [FromServices] SubmitCommentHandler handler,
            CancellationToken ct)
        {
            var request = new SubmitCommentRequest(UserId, bookId, dto.Body, dto.IsSpoiler);
            var result = await handler.Handle(request, ct);
            return Ok(result);
        }

        [Authorize(Roles = "Reader")]
        [HttpPut("{commentId}")]
        public async Task<IActionResult> EditComment(
            [FromRoute] int commentId,
            [FromBody] SubmitCommentDto dto,
            [FromServices] EditCommentHandler handler,
            CancellationToken ct)
        {
            var request = new EditCommentRequest(UserId, commentId, dto.Body);
            await handler.Handle(request, ct);
            return NoContent();
        }

        [Authorize(Roles = "Reader")]
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(
            [FromRoute] int commentId,
            [FromServices] DeleteCommentHandler handler,
            CancellationToken ct)
        {
            var request = new DeleteCommentRequest(UserId, commentId);
            await handler.Handle(request, ct);
            return NoContent();
        }

        [Authorize(Roles = "Reader")]
        [HttpPost("{commentId}/vote")]
        public async Task<IActionResult> VoteOnComment(
            [FromRoute] int commentId,
            [FromBody] VoteDto dto,
            [FromServices] VoteOnCommentHandler handler,
            CancellationToken ct)
        {
            var request = new VoteOnCommentRequest(UserId, commentId, dto.VoteType);
            await handler.Handle(request, ct);
            return NoContent();
        }
    }
}
