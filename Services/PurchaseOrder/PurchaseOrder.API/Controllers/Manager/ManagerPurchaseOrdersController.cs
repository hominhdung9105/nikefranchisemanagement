using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Manager.Commands;
using PurchaseOrder.Application.Features.Manager.Queries;
using Shared.Common.Extensions;

namespace PurchaseOrder.API.Controllers.Manager;

[ApiController]
[Route("api/manager/purchase-orders")]
[Authorize(Roles = "Manager")]
public class ManagerPurchaseOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public ManagerPurchaseOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        try
        {
            var result = await _mediator.Send(new CreateManagerPurchaseOrderCommand(franchiseeId, storeId, request));
            return Created($"/api/manager/purchase-orders/{result.Id}", result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetPurchaseOrders([FromQuery] PurchaseOrderFilterDto filter)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        return Ok(await _mediator.Send(new GetManagerPurchaseOrdersQuery(storeId, filter)));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPurchaseOrderById(Guid id)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var po = await _mediator.Send(new GetManagerPurchaseOrderByIdQuery(id, storeId));
            return po == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(po);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/deliver")]
    public async Task<IActionResult> DeliverPurchaseOrder(Guid id, [FromBody] DeliverPurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var managerStoreId = User.GetStoreId();
        if (managerStoreId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var success = await _mediator.Send(new DeliverPurchaseOrderCommand(id, request, managerStoreId));
            if (!success)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            return Ok(new { message = "Purchase Order delivered and stock updated." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}
