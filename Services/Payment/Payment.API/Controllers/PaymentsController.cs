using Microsoft.AspNetCore.Mvc;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Interfaces.Services;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("by-order/{orderId:guid}")]
        public async Task<IActionResult> GetByOrderId(Guid orderId)
        {
            var result = await _service.GetByOrderIdAsync(orderId);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPost("offline")]
        public async Task<IActionResult> CreateOffline([FromBody] CreateOfflinePaymentRequest request)
        {
            try
            {
                var result = await _service.CreateOfflinePaymentAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
