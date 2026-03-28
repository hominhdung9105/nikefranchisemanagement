using Inventory.Application.Features.Admin.Queries.GetStoreById;
using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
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
            throw new ApiException(ResponseError.Unauthorized);

        return Ok(await _mediator.Send(new GetStoreByIdQuery(storeId)));
    }

    [HttpGet("stores/{storeId:guid}/inventory")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId, [FromQuery] PaginationRequest request)
    {
        var managerStoreId = User.GetStoreId();
        if (managerStoreId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        if (managerStoreId != storeId)
            throw new ApiException(ResponseError.Forbidden);

        return Ok(await _mediator.Send(new GetFranchiseeStoreInventoryQuery(storeId, request)));
    }

    [HttpGet("stores/{storeId:guid}")]
    public async Task<IActionResult> GetStoreById(Guid storeId)
    {
        var managerStoreId = User.GetStoreId();
        if (managerStoreId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        if (managerStoreId != storeId)
            throw new ApiException(ResponseError.Forbidden);

        return Ok(await _mediator.Send(new GetStoreByIdQuery(storeId)));
    }
}
