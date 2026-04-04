using Inventory.Application.Features.Admin.Commands.AdvanceStoreStage;
using Inventory.Application.Features.Admin.Queries.CountOperationalStores;
using Inventory.Application.Features.Admin.Queries.GetStoreById;
using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using Inventory.Application.Features.Admin.Queries.GetStoresByInspector;
using Inventory.Application.Features.Admin.Queries.ValidateStoreAssignment;
using Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;
using Inventory.Application.Features.Common.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Security;

namespace Inventory.API.Controllers.Internal;

[ApiController]
[Route("api/internal/stores")]
[InternalApiKey]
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

    [HttpGet("inspector/{inspectorId:guid}")]
    public async Task<IActionResult> GetStoresByInspector(Guid inspectorId)
    {
        var result = await _mediator.Send(new GetStoresByInspectorQuery(inspectorId, new PaginationRequest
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

    [HttpPost("franchisees/count-operational")]
    public async Task<IActionResult> CountOperationalStoresByFranchisees(
        [FromBody] CountOperationalStoresByFranchiseesRequest request)
    {
        var result = await _mediator.Send(new CountOperationalStoresByFranchiseesQuery(
            request.FranchiseeIds.Distinct().ToList()));

        return Ok(result.Data ?? new List<FranchiseeStoreCountResponse>());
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

    [HttpGet("{storeId:guid}/validate-assignment")]
    public async Task<IActionResult> ValidateStoreAssignment(Guid storeId, [FromQuery] Guid inspectorId)
    {
        var result = await _mediator.Send(new ValidateStoreAssignmentQuery(storeId, inspectorId));
        return Ok(result.Data ?? new StoreValidationResponse());
    }

    [HttpPost("{storeId:guid}/advance-stage")]
    public async Task<IActionResult> AdvanceStage(Guid storeId, [FromBody] AdvanceStoreStageRequest request)
        => Ok(await _mediator.Send(new AdvanceStoreStageCommand(storeId, request.ChangedBy ?? Guid.Empty, request.Note)));
}
