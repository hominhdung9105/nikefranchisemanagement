using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;
using Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    /// <summary>Franchisee xem danh sách store của mình</summary>
    [HttpGet]
    public async Task<IActionResult> GetMyStores()
    {
        var franchiseeId = User.GetFranchiseeId();
        return Ok(await _mediator.Send(new GetStoresByFranchiseeQuery(franchiseeId)));
    }

    /// <summary>Franchisee xem inventory cua mot store thuoc ve minh</summary>
    [HttpGet("{storeId:guid}/inventory")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId)
    {
        var franchiseeId = User.GetFranchiseeId();

        var validation = await _mediator.Send(new ValidateStoreOwnershipQuery(storeId, franchiseeId));
        if (!validation.Data.IsValid)
        {
            throw new ApiException(ResponseError.StoreNotBelongToFranchisee);
        }

        return Ok(await _mediator.Send(new GetFranchiseeStoreInventoryQuery(storeId)));
    }
}
