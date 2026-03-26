using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;
using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.Franchisee;

[ApiController]
[Route("api/franchisee/stores")]
[Authorize(Roles = "Franchisee")]
public class FranchiseeStoreController : ControllerBase
{
    private readonly IMediator _mediator;

    public FranchiseeStoreController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMyStores([FromQuery] PaginationRequest request)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        return Ok(await _mediator.Send(new GetStoresByFranchiseeQuery(franchiseeId, request)));
    }

    [HttpGet("{storeId:guid}/inventory")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId, [FromQuery] PaginationRequest request)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        var validation = await _mediator.Send(new ValidateStoreOwnershipQuery(storeId, franchiseeId));
        if (validation.Data?.IsValid != true)
            throw new ApiException(ResponseError.StoreNotBelongToFranchisee);

        return Ok(await _mediator.Send(new GetFranchiseeStoreInventoryQuery(storeId, request)));
    }
}
