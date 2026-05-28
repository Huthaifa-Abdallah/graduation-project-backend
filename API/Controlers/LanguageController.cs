using Application.Language.AddLanguage;
using Application.Language.DeleteLanguage;
using Application.Language.GetLanguages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Route("api/languages")]
    [ApiController]
    [Authorize]
    public class LanguageController : ControllerBase
    {
        // GET: api/languages
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetLanguages(
            [FromServices] GetLanguagesHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        // POST: api/languages
        [HttpPost]
        public async Task<IActionResult> AddLanguage(
            [FromBody] AddLanguageRequest request,
            [FromServices] AddLanguageHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(request, ct);
            return Ok(new { message = "Language added successfully." });
        }

        // DELETE: api/languages/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLanguage(
            int id,
            [FromServices] DeleteLanguageHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, ct);
            return Ok(new { message = "Language deleted successfully." });
        }
    }
}
