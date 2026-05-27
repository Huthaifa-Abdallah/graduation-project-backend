using Application.ReaderLevel.CreateReaderLevel;
using Application.ReaderLevel.UpdateReaderLevel;
using Application.ReaderLevel.DeleteReaderLevel;
using Application.ReaderLevel.GetAllReaderLevels;
using Application.ReaderLevel.GetReaderLevelById;
using Application.ReaderLevel.SetDefaultReaderLevel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/reader-levels")]
    public class ReaderLevelsController : ControllerBase
    {
        /// <summary>
        /// Get all reader levels ordered by level number.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllLevels(
            [FromServices] GetAllReaderLevelsHandler handler,
            CancellationToken ct)
        {
            var levels = await handler.Handle(ct);
            return Ok(levels);
        }

        /// <summary>
        /// Get a specific reader level by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLevelById(
            int id,
            [FromServices] GetReaderLevelByIdHandler handler,
            CancellationToken ct)
        {
            var level = await handler.Handle(id, ct);
            return Ok(level);
        }

        /// <summary>
        /// Create a new reader level (Admin only).
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateLevel(
            [FromBody] CreateReaderLevelRequest request,
            [FromServices] CreateReaderLevelHandler handler,
            CancellationToken ct)
        {
            var level = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetLevelById), new { id = level.Id }, level);
        }

        /// <summary>
        /// Update an existing reader level (Admin only).
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLevel(
            int id,
            [FromBody] UpdateReaderLevelRequest request,
            [FromServices] UpdateReaderLevelHandler handler,
            CancellationToken ct)
        {
            var level = await handler.Handle(id, request, ct);
            return Ok(level);
        }

        /// <summary>
        /// Delete a reader level (Admin only). Cannot delete the default level.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLevel(
            int id,
            [FromServices] DeleteReaderLevelHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return NoContent();
        }

        /// <summary>
        /// Set a reader level as the default fallback level (Admin only).
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/set-default")]
        public async Task<IActionResult> SetDefaultLevel(
            int id,
            [FromServices] SetDefaultReaderLevelHandler handler,
            CancellationToken ct)
        {
            var level = await handler.Handle(id, ct);
            return Ok(level);
        }
    }
}
