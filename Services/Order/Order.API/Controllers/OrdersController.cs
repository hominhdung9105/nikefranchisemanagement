using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.Application.DTOs;
using Order.Application.Features.Orders.Commands;
using Order.Application.Features.Orders.Queries;
using Shared.Common.Extensions;

namespace Order.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Staff")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("metrics/{storeId:guid}")]
    public async Task<IActionResult> GetStoreMetrics(Guid storeId)
        => Ok(await _mediator.Send(new GetStoreMetricsQuery(storeId)));

    [HttpGet("franchisee/{franchiseeId:guid}/revenue")]
    public async Task<IActionResult> GetFranchiseeRevenue(Guid franchiseeId, [FromQuery] string period = "month")
        => Ok(await _mediator.Send(new GetFranchiseeRevenueQuery(franchiseeId, period)));

    [HttpGet("franchisee/{franchiseeId:guid}/revenue/monthly")]
    public async Task<IActionResult> GetFranchiseeMonthlyRevenue(Guid franchiseeId, [FromQuery] int monthsBack = 6)
        => Ok(await _mediator.Send(new GetFranchiseeMonthlyRevenueQuery(franchiseeId, monthsBack)));

    [HttpGet("franchisee/{franchiseeId:guid}/revenue/by-store")]
    public async Task<IActionResult> GetFranchiseeRevenueByStore(Guid franchiseeId)
        => Ok(await _mediator.Send(new GetFranchiseeRevenueByStoreQuery(franchiseeId)));

    [HttpPost("{orderId:guid}/vnpay")]
    public async Task<IActionResult> InitVnPayPayment(Guid orderId, [FromBody] InitVnPayOrderDto request)
        => Ok(await _mediator.Send(new InitVnPayOrderCommand(orderId, request, User.GetStoreId(), User.GetUserId())));

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto request)
        => StatusCode(StatusCodes.Status201Created, await _mediator.Send(new CreateOrderCommand(
            request,
            User.GetStoreId(),
            User.GetFranchiseeId(),
            User.GetUserId())));
}
