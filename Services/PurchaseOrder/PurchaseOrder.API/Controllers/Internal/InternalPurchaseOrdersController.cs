using MediatR;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.Features.Common.Dtos;
using PurchaseOrder.Application.Features.Internal.Queries;
using Shared.Common.Security;

namespace PurchaseOrder.API.Controllers.Internal;

[ApiController]
[Route("api/internal/purchase-orders")]
[InternalApiKey]
public class InternalPurchaseOrdersController : ControllerBase
{
    private readonly IMediator _mediator;

    public InternalPurchaseOrdersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("franchisee/{franchiseeId:guid}")]
    public async Task<IActionResult> GetByFranchisee(Guid franchiseeId, [FromQuery] PurchaseOrderFilterDto filter)
        => Ok(await _mediator.Send(new GetInternalPurchaseOrdersByFranchiseeQuery(franchiseeId, filter)));

    [HttpGet("franchisee/{franchiseeId:guid}/count")]
    public async Task<IActionResult> GetCountByFranchisee(Guid franchiseeId, [FromQuery] PurchaseOrderFilterDto filter)
    {
        var totalCount = await _mediator.Send(new GetInternalPurchaseOrderCountByFranchiseeQuery(franchiseeId, filter));
        return Ok(new { TotalCount = totalCount });
    }

    [HttpGet("store/{storeId:guid}/pending")]
    [HttpGet("~/api/purchase-orders/store/{storeId:guid}/pending")]
    public async Task<IActionResult> GetPendingByStore(Guid storeId)
    {
        return Ok(await _mediator.Send(new GetPendingShippedByStoreQuery(storeId)));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var po = await _mediator.Send(new GetInternalPurchaseOrderByIdQuery(id));
        return po == null ? NotFound() : Ok(po);
    }

    [HttpPost("{id:guid}/complete-payment")]
    public async Task<IActionResult> CompletePayment(Guid id)
    {
        var result = await _mediator.Send(new Application.Features.Internal.Commands.CompletePurchaseOrderPaymentCommand(id));
        return result ? Ok(new { message = "Payment completed." }) : NotFound();
    }
}
