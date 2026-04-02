using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.Application.DTOs;
using Order.Application.Dtos.Orders;
using Order.Application.Features.Orders.Commands;
using Order.Application.Features.Orders.Queries;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Order.API.Controllers.Pos;

[ApiController]
[Route("api/pos/orders")]
[Authorize(Roles = "Staff,Manager")]
public class PosOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public PosOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] PosOrderListRequest request)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await _mediator.Send(new GetPosOrdersQuery(storeId, request)));
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto request)
        => StatusCode(StatusCodes.Status201Created, await _mediator.Send(new CreateOrderCommand(
            request,
            User.GetStoreId(),
            User.GetFranchiseeId(),
            User.GetUserId())));

    [HttpPost("{orderId:guid}/payments/vnpay")]
    public async Task<IActionResult> InitVnPayPayment(Guid orderId, [FromBody] InitVnPayOrderDto request)
        => Ok(await _mediator.Send(new InitVnPayOrderCommand(orderId, request, User.GetStoreId(), User.GetUserId())));

    [HttpGet("by-code/{code}")]
    public async Task<IActionResult> GetByCode(string code)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await _mediator.Send(new GetPosOrderByCodeQuery(code, storeId)));
    }

    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetById(Guid orderId)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await _mediator.Send(new GetPosOrderByIdQuery(orderId, storeId)));
    }
}
