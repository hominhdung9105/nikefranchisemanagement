using Inventory.Application.Features.Admin.Queries.CountOperationalStores;
using Inventory.Application.Features.Admin.Queries.GetStoreById;
using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;

namespace Inventory.API.Controllers.Internal;

[ApiController]
[Route("api/internal/stores")]
public class InternalStoresController : ControllerBase
{
    private readonly IMediator _mediator;

    public InternalStoresController(IMediator mediator) => _mediator = mediator;

    [HttpGet("franchisee/{franchiseeId:guid}")]
    public async Task<IActionResult> GetStoresByFranchisee(Guid franchiseeId)
    {
        var result = await _mediator.Send(new GetStoresByFranchiseeQuery(franchiseeId, new PaginationRequest
        {
            Page = 1,
            PageSize = int.MaxValue
        }));

        return Ok(result.Data?.Items ?? new List<StoreResponse>());
    }

    [HttpGet("franchisee/{franchiseeId:guid}/count-operational")]
    public async Task<IActionResult> CountOperationalStores(Guid franchiseeId)
    {
        var result = await _mediator.Send(new CountOperationalStoresQuery(franchiseeId));
        return Ok(result.Data ?? new StoreCountResponse());
    }

    [HttpGet("{storeId:guid}")]
    public async Task<IActionResult> GetStoreById(Guid storeId)
    {
        var result = await _mediator.Send(new GetStoreByIdQuery(storeId));
        return Ok(result.Data);
    }

    [HttpGet("{storeId:guid}/validate-ownership")]
    public async Task<IActionResult> ValidateStoreOwnership(Guid storeId, [FromQuery] Guid franchiseeId)
    {
        var result = await _mediator.Send(new ValidateStoreOwnershipQuery(storeId, franchiseeId));
        return Ok(result.Data ?? new StoreValidationResponse());
    }
}
