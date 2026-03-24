using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Features.Payments.Queries;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PaymentsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetPaymentByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpGet("by-order/{orderId:guid}")]
        public async Task<IActionResult> GetByOrderId(Guid orderId)
        {
            var result = await _mediator.Send(new GetPaymentByOrderIdQuery(orderId));
            return result is null ? NotFound() : Ok(result);
        }
    }
}
