using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using PurchaseOrder.Application.Features.Admin.Queries;
using PurchaseOrder.Application.Features.Common.Commands;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Franchisee.Queries;
using PurchaseOrder.Application.Features.Manager.Queries;
using PurchaseOrder.Domain.Enums;
using Shared.Common.Extensions;

namespace PurchaseOrder.API.Controllers;

[ApiController]
[Route("api/purchase-orders")]
[Authorize(Roles = "Admin,Manager,Franchisee")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public PurchaseOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("statuses")]
    public IActionResult GetStatuses()
    {
        var statuses = Enum.GetValues<PurchaseOrderStatus>()
            .Select(status => new PurchaseOrderStatusDto
            {
                Value = (byte)status,
                Name = status.ToString(),
                DisplayName = status switch
                {
                    PurchaseOrderStatus.Draft => "Draft",
                    PurchaseOrderStatus.Submitted => "Submitted",
                    PurchaseOrderStatus.Approved => "Approved",
                    PurchaseOrderStatus.Shipped => "Shipped",
                    PurchaseOrderStatus.Delivered => "Delivered",
                    PurchaseOrderStatus.Rejected => "Rejected",
                    PurchaseOrderStatus.PendingFranchiseeApproval => "Pending Franchisee Approval",
                    PurchaseOrderStatus.CancelledByFranchisee => "Cancelled by Franchisee",
                    _ => status.ToString()
                }
            })
            .OrderBy(status => status.Value)
            .ToList();

        return Ok(statuses);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPurchaseOrderDetail(Guid id)
    {
        try
        {
            var purchaseOrder = await ResolvePurchaseOrderAsync(id);
            return purchaseOrder == null
                ? NotFound(new { message = $"Purchase Order {id} not found." })
                : Ok(purchaseOrder);
        }
        catch (UnauthorizedAccessException ex)
        {
            return StatusCode(403, new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/confirm-receipt")]
    [Authorize(Roles = "Manager,Franchisee")]
    public async Task<IActionResult> ConfirmReceipt(Guid id)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        try
        {
            var request = await ReadConfirmReceiptRequestAsync();
            var success = await _mediator.Send(new ConfirmPurchaseOrderReceiptCommand(id, request, storeId));
            if (!success)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            return Ok(new { message = "Purchase Order received and stock updated." });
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
        catch (JsonException)
        {
            return BadRequest(new { message = "Invalid JSON payload." });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }

    private async Task<PurchaseOrderDto?> ResolvePurchaseOrderAsync(Guid id)
    {
        if (User.IsInRole("Admin"))
            return await _mediator.Send(new GetPurchaseOrderByIdQuery(id));

        if (User.IsInRole("Manager"))
        {
            var storeId = User.GetStoreId();
            if (storeId == Guid.Empty)
                throw new UnauthorizedAccessException("Cannot identify store from token.");

            return await _mediator.Send(new GetManagerPurchaseOrderByIdQuery(id, storeId));
        }

        if (User.IsInRole("Franchisee"))
        {
            var franchiseeId = User.GetFranchiseeId();
            if (franchiseeId == Guid.Empty)
                throw new UnauthorizedAccessException("Cannot identify franchisee from token.");

            return await _mediator.Send(new GetFranchiseePurchaseOrderByIdQuery(id, franchiseeId));
        }

        throw new UnauthorizedAccessException("You are not authorized to view this purchase order.");
    }

    private async Task<DeliverPurchaseOrderRequest> ReadConfirmReceiptRequestAsync()
    {
        if (Request.ContentLength is null or 0)
            return new DeliverPurchaseOrderRequest();

        var request = await JsonSerializer.DeserializeAsync<DeliverPurchaseOrderRequest>(
            Request.Body,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        return request ?? new DeliverPurchaseOrderRequest();
    }
}
