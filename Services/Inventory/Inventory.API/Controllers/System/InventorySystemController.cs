using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Features.Inventory.Commands.AddStock;
using Inventory.Application.Features.Inventory.Commands.DeductStock;
using Inventory.Application.Features.Inventory.Commands.UpdateInventory;
using Inventory.Application.Features.Inventory.Queries.CheckAvailability;
using Inventory.Application.Features.Inventory.Queries.GetInventoryByVariant;
using Inventory.Application.Features.Inventory.Queries.GetLowStockProducts;
using Inventory.Application.Features.Inventory.Queries.GetStoreInventory;
using Inventory.Application.Features.Inventory.Queries.GetStoresByVariantIds;
using Inventory.Application.Features.Inventory.Queries.SearchInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.System;

[ApiController]
[Route("api/inventory")]
public class InventorySystemController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventorySystemController(IMediator mediator) => _mediator = mediator;

    [HttpGet("store/{storeId:guid}")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId, [FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetStoreInventoryQuery(storeId, request)));

    [HttpGet("search")]
    public async Task<IActionResult> SearchInventory([FromQuery] InventorySearchRequest request)
        => Ok(await _mediator.Send(new SearchInventoryQuery(request)));

    [HttpGet("store/{storeId:guid}/variant/{productVariantId:guid}")]
    public async Task<IActionResult> GetInventoryByVariant(Guid storeId, Guid productVariantId)
        => Ok(await _mediator.Send(new GetInventoryByVariantQuery(storeId, productVariantId)));

    [Authorize]
    [HttpPut("store/{storeId:guid}/variant/{productVariantId:guid}")]
    public async Task<IActionResult> UpdateInventory(
        Guid storeId,
        Guid productVariantId,
        [FromBody] UpdateStockRequest request)
        => Ok(await _mediator.Send(new UpdateInventoryCommand(storeId, productVariantId, request, User.GetUserId())));

    [HttpPost("stores/{storeId:guid}/deduct-stock")]
    public async Task<IActionResult> DeductStock(Guid storeId, [FromBody] DeductStockRequest request)
        => Ok(await _mediator.Send(new DeductStockCommand(storeId, request, User.GetUserId())));

    [HttpPost("stores/{storeId:guid}/add-stock")]
    public async Task<IActionResult> AddStock(Guid storeId, [FromBody] AddStockRequest request)
        => Ok(await _mediator.Send(new AddStockCommand(storeId, request, User.GetUserId())));

    [HttpGet("stores/{storeId:guid}/low-stock")]
    public async Task<IActionResult> GetLowStockProducts(Guid storeId, [FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetLowStockProductsQuery(storeId, request)));

    [HttpPost("check-availability")]
    public async Task<IActionResult> CheckAvailability([FromBody] CheckAvailabilityRequest request)
        => Ok(await _mediator.Send(new CheckAvailabilityQuery(request)));

    [HttpPost("stores-by-variants")]
    public async Task<IActionResult> GetStoresByVariantIds([FromBody] IEnumerable<Guid> variantIds)
        => Ok(await _mediator.Send(new GetStoresByVariantIdsQuery(variantIds)));
}
