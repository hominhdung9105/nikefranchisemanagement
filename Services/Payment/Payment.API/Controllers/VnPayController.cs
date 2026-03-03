using Microsoft.AspNetCore.Mvc;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Interfaces.Services;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/payments/vnpay")]
    public class VnPayController : ControllerBase
    {
        private readonly IPaymentService _service;

        public VnPayController(IPaymentService service)
        {
            _service = service;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateVnPayPaymentRequest request)
        {
            var ipAddress = HttpContext.Connection.RemoteIpAddress;

            var clientIp = ipAddress == null
                ? "127.0.0.1"
                : ipAddress.MapToIPv4().ToString();

            try
            {
                var result = await _service.CreateVnPayPaymentAsync(request, clientIp);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("verify")]
        public async Task<IActionResult> Return()
        {
            var dict = Request.Query.ToDictionary(k => k.Key, v => (string?)v.Value);
            var result = await _service.VerifyVnPayReturnAsync(dict);
            return Ok(result);
        }

        [HttpGet("ipn")]
        public async Task<IActionResult> Ipn()
        {
            var dict = Request.Query.ToDictionary(k => k.Key, v => (string?)v.Value);

            try
            {
                var payment = await _service.ProcessVnPayIpnAsync(dict);
                return Ok(payment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("ipn")]
        public async Task<IActionResult> IpnPost([FromForm] Dictionary<string, string> form)
        {
            var dict = (IReadOnlyDictionary<string, string?>)form.ToDictionary(k => k.Key, v => (string?)v.Value);

            try
            {
                var payment = await _service.ProcessVnPayIpnAsync(dict);
                return Ok(payment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
