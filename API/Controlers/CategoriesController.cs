using Application.Category.CreateCategory;
using Application.Category.GetCategories;
using Application.Category.GetCategoryById;
using Application.Category.UpdateCategory;
using Application.Category.DeleteCategory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;


namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CreateCategoryRequest request,
            [FromServices] CreateCategoryHandler handler,
            CancellationToken ct)
        {
            var response = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetCategoryById), new { id = response.CategoryId }, response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCategories(
            [FromQuery] bool includeInactive,
            [FromServices] GetCategoriesHandler handler,
            CancellationToken ct)
        {
            var categories = await handler.Handle(includeInactive, ct);
            return Ok(categories);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(
            int id,
            [FromServices] GetCategoryByIdHandler handler,
            CancellationToken ct)
        {
            var category = await handler.Handle(id, ct);
            return Ok(category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            [FromBody] UpdateCategoryRequest request,
            [FromServices] UpdateCategoryHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, request, ct);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(
            int id,
            [FromServices] DeleteCategoryHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return NoContent();
        }
    }
}