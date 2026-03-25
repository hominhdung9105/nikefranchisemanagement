using Inventory.Application.Features.Admin.Queries.GetStoreById;
using Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.Manager;

[ApiController]
[Route("api/manager")]
[Authorize(Roles = "Manager")]
public class ManagerStoreController : ControllerBase
{
    private readonly IMediator _mediator;

    public ManagerStoreController(IMediator mediator) => _mediator = mediator;

    [HttpGet("store")]
    public async Task<IActionResult> GetMyStore()
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        var result = await _mediator.Send(new GetStoreByIdQuery(storeId));
        return Ok(result);
    }

    [HttpGet("stores/{storeId:guid}/inventory")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId)
    {
        var managerStoreId = User.GetStoreId();
        if (managerStoreId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        if (managerStoreId != storeId)
            return StatusCode(403, new { message = "You are not authorized to view inventory of this store." });

        var result = await _mediator.Send(new GetFranchiseeStoreInventoryQuery(storeId));
        return Ok(result);
    }

    [HttpGet("stores/{storeId:guid}")]
    public async Task<IActionResult> GetStoreById(Guid storeId)
    {
        var managerStoreId = User.GetStoreId();
        if (managerStoreId == Guid.Empty)
            return Unauthorized(new { message = "Cannot identify store from token." });

        if (managerStoreId != storeId)
            return StatusCode(403, new { message = "You are not authorized to view this store." });

        var result = await _mediator.Send(new GetStoreByIdQuery(storeId));
        return Ok(result);
    }
}
