using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.Features.Admin.Commands;
using PurchaseOrder.Application.Features.Admin.Queries;
using PurchaseOrder.Application.Features.Common.Dtos;
using Shared.Common.Extensions;

namespace PurchaseOrder.API.Controllers.Admin;

[ApiController]
[Route("api/admin/purchase-orders")]
[Authorize(Roles = "Admin")]
public class AdminPurchaseOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminPurchaseOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetPurchaseOrders([FromQuery] PurchaseOrderFilterDto filter)
    {
        return Ok(await _mediator.Send(new GetPurchaseOrdersQuery(filter)));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPurchaseOrderById(Guid id)
    {
        var po = await _mediator.Send(new GetPurchaseOrderByIdQuery(id));
        return po == null ? NotFound(new { message = $"Purchase Order {id} not found." }) : Ok(po);
    }

    [HttpPatch("{id:guid}/approve")]
    public async Task<IActionResult> ApprovePurchaseOrder(Guid id, [FromBody] ApprovePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var adminUserId = User.GetUserId();
        if (adminUserId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify admin from token." });

        try
        {
            var success = await _mediator.Send(new ApprovePurchaseOrderCommand(id, request, adminUserId));
            if (!success)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            return Ok(new { message = "Purchase Order approved successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/reject")]
    public async Task<IActionResult> RejectPurchaseOrder(Guid id, [FromBody] RejectPurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var success = await _mediator.Send(new RejectPurchaseOrderCommand(id, request));
            if (!success)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            return Ok(new { message = "Purchase Order rejected successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/ship")]
    public async Task<IActionResult> ShipPurchaseOrder(Guid id)
    {
        try
        {
            var success = await _mediator.Send(new ShipPurchaseOrderCommand(id));
            if (!success)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            return Ok(new { message = "Purchase Order shipped successfully." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
