using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Features.Payments.Commands;
using Shared.Common.Security;

namespace Payment.API.Controllers;

[ApiController]
[Route("api/payments/internal")]
[InternalApiKey]
public class InternalPaymentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public InternalPaymentsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("cash")]
    public async Task<IActionResult> CreateCash([FromBody] CreateCashPaymentRequest request)
        => Ok(await _mediator.Send(new CreateCashPaymentCommand(request)));

    [HttpPost("vnpay/init")]
    public async Task<IActionResult> InitVnPay([FromBody] InitVnPayInternalRequest request)
        => Ok(await _mediator.Send(new InitVnPayPaymentCommand(request)));
}
