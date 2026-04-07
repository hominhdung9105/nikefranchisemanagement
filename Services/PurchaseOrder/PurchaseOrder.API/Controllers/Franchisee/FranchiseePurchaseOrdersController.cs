using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Franchisee.Commands;
using PurchaseOrder.Application.Features.Franchisee.Queries;
using Shared.Common.Extensions;

namespace PurchaseOrder.API.Controllers.Franchisee;

[ApiController]
[Route("api/franchisee/purchase-orders")]
[Authorize(Roles = "Franchisee")]
public class FranchiseePurchaseOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public FranchiseePurchaseOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new CreateFranchiseePurchaseOrderCommand(franchiseeId, storeId, request));
            return Created($"/api/franchisee/purchase-orders/{result.Id}", new { message = "Purchase Order created successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePurchaseOrder(Guid id, [FromBody] UpdatePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new UpdateFranchiseePurchaseOrderCommand(id, franchiseeId, storeId, request));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    [HttpPatch("{id:guid}/approve")]
    public async Task<IActionResult> ApproveManagerPurchaseOrder(Guid id)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new ApproveManagerPurchaseOrderCommand(id, franchiseeId, storeId));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    [HttpPatch("{id:guid}/reject")]
    public async Task<IActionResult> RejectManagerPurchaseOrder(Guid id, [FromBody] RejectPurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new RejectManagerPurchaseOrderCommand(id, franchiseeId, storeId, request));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    [HttpGet("{id:guid}/edit-data")]
    public async Task<IActionResult> GetPurchaseOrderForEdit(Guid id)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new GetFranchiseePurchaseOrderForEditQuery(id, franchiseeId, storeId));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> CancelPurchaseOrder(Guid id, [FromBody] CancelPurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new CancelFranchiseePurchaseOrderCommand(id, franchiseeId, storeId, request));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    // ─── Manager-created PO: Franchisee edits ───────────────────────────────

    [HttpGet("manager/{id:guid}/edit-data")]
    public async Task<IActionResult> GetManagerPurchaseOrderForEdit(Guid id)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new GetManagerCreatedPOForEditQuery(id, franchiseeId, storeId));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    [HttpPut("manager/{id:guid}")]
    public async Task<IActionResult> UpdateManagerPurchaseOrder(Guid id, [FromBody] UpdatePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var result = await _mediator.Send(new UpdateManagerCreatedPOCommand(id, franchiseeId, storeId, request));
            return result == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(result);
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

    [HttpGet]
    public async Task<IActionResult> GetPurchaseOrders([FromQuery] PurchaseOrderFilterDto filter)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        return Ok(await _mediator.Send(new GetFranchiseePurchaseOrdersQuery(franchiseeId, filter)));
    }

    [HttpPost("{id:guid}/payments/vnpay-init")]
    public async Task<IActionResult> InitPayment(Guid id, [FromBody] InitPurchaseOrderPaymentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify franchisee from token." });

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        var staffId = User.GetUserId();

        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();

        try
        {
            var paymentUrl = await _mediator.Send(new InitPurchaseOrderPaymentCommand(id, franchiseeId, storeId, request.ReturnUrl, clientIp, staffId));
            return paymentUrl == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(new { PaymentUrl = paymentUrl });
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
