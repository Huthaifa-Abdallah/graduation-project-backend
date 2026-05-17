using Application.AI.ChatWithOwl;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController : ControllerBase
{
    /// <summary>
    /// Send a message to Owl AI and receive a book-focused assistant reply.
    /// Supports optional conversation history for multi-turn chat.
    /// </summary>
    /// <remarks>
    /// The history array should follow the pattern:
    /// [{ "role": "user", "content": "..." }, { "role": "assistant", "content": "..." }]
    /// The frontend is responsible for maintaining and passing history.
    /// </remarks>
    [HttpPost("chat")]
    public async Task<IActionResult> Chat(
        [FromBody] ChatWithOwlRequest request,
        [FromServices] ChatWithOwlHandler handler,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { error = "Message cannot be empty." });

        var result = await handler.Handle(request, ct);
        return Ok(result);
    }
}
