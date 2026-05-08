using Application.Discount.CreateDiscount;
using Application.Discount.ReviewDiscount;
using Application.Discount.GetPendingDiscounts;
using Application.Discount.GetMyDiscounts;
using Application.Discount.ApplyTokenDiscount;
using Application.Discount.CancelTokenDiscount;
using Application.Discount.CompleteDiscountPurchase;
using Application.Discount.GetBookDiscount;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DiscountController : ControllerBase
    {
        // ── Author Endpoints ───────────────────────────────────────

        /// <summary>
        /// SRS Section 3.1: Author creates a discount for their book.
        /// </summary>
        [Authorize(Roles = "Author")]
        [HttpPost]
        public async Task<IActionResult> CreateDiscount(
            [FromBody] CreateDiscountRequest request,
            [FromServices] CreateDiscountHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            await handler.Handle(userId, request, ct);
            return Ok(new { Message = "Discount submitted for admin review." });
        }

        /// <summary>
        /// Author views all their discounts and statuses.
        /// </summary>
        [Authorize(Roles = "Author")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyDiscounts(
            [FromServices] GetMyDiscountsHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var result = await handler.Handle(userId, ct);
            return Ok(result);
        }

        // ── Admin Endpoints ────────────────────────────────────────

        /// <summary>
        /// SRS Section 4.1: Admin views all pending discount submissions.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingDiscounts(
            [FromServices] GetPendingDiscountsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        /// <summary>
        /// SRS Section 4.2: Admin approves or rejects a discount.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("{discountId}/review")]
        public async Task<IActionResult> ReviewDiscount(
            int discountId,
            [FromBody] ReviewDiscountRequest request,
            [FromServices] ReviewDiscountHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(discountId, request, ct);
            return NoContent();
        }

        // ── User/Checkout Endpoints ────────────────────────────────

        /// <summary>
        /// SRS Section 5.1: Get the active discount for a book (for display on detail page).
        /// </summary>
        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetBookDiscount(
            int bookId,
            [FromServices] GetBookDiscountHandler handler,
            CancellationToken ct)
        {
            int? userId = null;
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var parsedId))
                userId = parsedId;

            var result = await handler.Handle(bookId, userId, ct);
            if (result == null)
                return Ok(new { HasDiscount = false });

            return Ok(new { HasDiscount = true, Discount = result });
        }

        /// <summary>
        /// SRS Section 5.3: User applies a token-based discount at checkout.
        /// </summary>
        [Authorize]
        [HttpPost("{discountId}/apply")]
        public async Task<IActionResult> ApplyTokenDiscount(
            int discountId,
            [FromServices] ApplyTokenDiscountHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            var result = await handler.Handle(userId, discountId, ct);
            return Ok(result);
        }

        /// <summary>
        /// SRS Section 5.4: User cancels checkout — tokens are refunded.
        /// </summary>
        [Authorize]
        [HttpPost("{discountId}/cancel")]
        public async Task<IActionResult> CancelTokenDiscount(
            int discountId,
            [FromServices] CancelTokenDiscountHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            await handler.Handle(userId, discountId, ct);
            return Ok(new { Message = "Discount cancelled. Tokens have been refunded." });
        }

        /// <summary>
        /// SRS Section 5.3 (step 5): User completes purchase with discount applied.
        /// </summary>
        [Authorize]
        [HttpPost("{discountId}/complete")]
        public async Task<IActionResult> CompleteDiscountPurchase(
            int discountId,
            [FromServices] CompleteDiscountPurchaseHandler handler,
            CancellationToken ct)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim is null || !int.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Valid user identifier not found in token.");

            await handler.Handle(userId, discountId, ct);
            return Ok(new { Message = "Purchase completed with discount." });
        }
    }
}
