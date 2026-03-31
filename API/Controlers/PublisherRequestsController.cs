using Application.PublisherRequest.GetAllRequests;
using Application.PublisherRequest.ReviewRequest;
using Application.PublisherRequest.SubmitRequest;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublisherRequestsController : ControllerBase
    {
        // POST api/publisherrequests
        [HttpPost]
        public async Task<IActionResult> Submit(
            [FromBody] SubmitPublisherRequestRequest request,
            [FromServices] SubmitPublisherRequestHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(request, ct);
            return CreatedAtAction(nameof(GetAll), new { }, result);
        }

        // GET api/publisherrequests  (admin only)
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllPublisherRequestsHandler handler,
            CancellationToken ct)
        {
            var result = await handler.Handle(ct);
            return Ok(result);
        }

        // PUT api/publisherrequests/3/review  (admin only)
        [HttpPut("{id}/review")]
        public async Task<IActionResult> Review(
            int id,
            [FromBody] ReviewPublisherRequestRequest request,
            [FromServices] ReviewPublisherRequestHandler handler,
            CancellationToken ct)
        {
            await handler.Handle(id, request, ct);
            return NoContent();
        }
    }
}
