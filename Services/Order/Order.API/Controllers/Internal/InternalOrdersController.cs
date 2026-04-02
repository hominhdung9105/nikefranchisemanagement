using MediatR;
using Microsoft.AspNetCore.Mvc;
using Order.Application.Features.Orders.Commands;
using Order.Application.Features.Orders.Queries;
using Shared.Common.Security;

namespace Order.API.Controllers.Internal;

[ApiController]
[Route("api/internal/orders")]
[InternalApiKey]
public class InternalOrdersController : ControllerBase
{
    private const string MessageIdHeader = "X-Message-Id";
    private readonly IMediator _mediator;

    public InternalOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{orderId:guid}/complete-payment")]
    public async Task<IActionResult> CompletePayment(
        Guid orderId,
        [FromHeader(Name = MessageIdHeader)] Guid? messageId)
        => Ok(await _mediator.Send(new CompleteOrderPaymentCommand(orderId, messageId)));

    [HttpGet("metrics/{storeId:guid}")]
    public async Task<IActionResult> GetStoreMetrics(Guid storeId)
        => Ok((await _mediator.Send(new GetStoreMetricsQuery(storeId))).Data);

    [HttpGet("franchisee/{franchiseeId:guid}/revenue")]
    public async Task<IActionResult> GetFranchiseeRevenue(Guid franchiseeId, [FromQuery] string period = "month")
        => Ok((await _mediator.Send(new GetFranchiseeRevenueQuery(franchiseeId, period))).Data);

    [HttpGet("franchisee/{franchiseeId:guid}/revenue/monthly")]
    public async Task<IActionResult> GetFranchiseeMonthlyRevenue(Guid franchiseeId, [FromQuery] int monthsBack = 6)
        => Ok((await _mediator.Send(new GetFranchiseeMonthlyRevenueQuery(franchiseeId, monthsBack))).Data);

    [HttpGet("franchisee/{franchiseeId:guid}/revenue/by-store")]
    public async Task<IActionResult> GetFranchiseeRevenueByStore(Guid franchiseeId)
        => Ok((await _mediator.Send(new GetFranchiseeRevenueByStoreQuery(franchiseeId))).Data);
}
