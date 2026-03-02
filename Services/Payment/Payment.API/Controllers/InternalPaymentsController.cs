using Microsoft.AspNetCore.Mvc;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Interfaces.Services;

namespace Payment.API.Controllers
{
    /// <summary>
    /// Internal APIs for service-to-service communication
    /// These endpoints are called by other services (e.g., Order Service)
    /// </summary>
    [ApiController]
    [Route("api/payments/internal")]
    public class InternalPaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;
        private readonly ILogger<InternalPaymentsController> _logger;

        public InternalPaymentsController(
            IPaymentService service,
            ILogger<InternalPaymentsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Create payment record for an order (called by Order Service after checkout)
        /// </summary>
        /// <remarks>
        /// This is an internal API that replaces the event-driven approach.
        /// Order Service calls this immediately after creating an order.
        /// 
        /// Idempotent: If payment already exists for the order, returns existing payment.
        /// </remarks>
        [HttpPost("create-record")]
        [ProducesResponseType(typeof(Payment.Application.Dtos.Payments.Responses.PaymentDto), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreatePaymentRecord([FromBody] CreatePaymentRecordRequest request)
        {
            _logger.LogInformation("📥 Internal API: Create payment record for order {OrderId}", request.OrderId);

            try
            {
                var result = await _service.CreatePaymentRecordAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create payment record for order {OrderId}", request.OrderId);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
