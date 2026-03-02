using Microsoft.AspNetCore.Mvc;
using Payment.Application.Dtos.Refunds.Requests;
using Payment.Application.Interfaces.Services;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RefundsController : ControllerBase
    {
        private readonly IRefundService _service;

        public RefundsController(IRefundService service)
        {
            _service = service;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("by-payment/{paymentId:guid}")]
        public async Task<IActionResult> GetByPaymentId(Guid paymentId)
        {
            var result = await _service.GetByPaymentIdAsync(paymentId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRefundRequest request)
        {
            try
            {
                var result = await _service.CreateRefundAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
