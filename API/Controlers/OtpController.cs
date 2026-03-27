using Application.Otp.SendOtp;
using Application.Otp.VerifyOtp;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace API.Controlers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OtpController : ControllerBase
    {
        private readonly SendOtpHandler _sendOtpHandler;
        private readonly VerifyOtpHandler _verifyOtpHandler;

        public OtpController(SendOtpHandler sendOtpHandler, VerifyOtpHandler verifyOtpHandler)
        {
            _sendOtpHandler = sendOtpHandler;
            _verifyOtpHandler = verifyOtpHandler;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendOtp([FromBody] SendOtpRequest request, CancellationToken ct)
        {
            var response = await _sendOtpHandler.Handle(request, ct);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken ct)
        {
            var response = await _verifyOtpHandler.Handle(request, ct);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}
