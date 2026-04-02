using Inventory.Application.Features.Admin.Commands.CreateStore;
using Inventory.Application.Features.Admin.Commands.UpdateStoreStatus;
using Inventory.Application.Features.Admin.Queries.CountOperationalStores;
using Inventory.Application.Features.Admin.Queries.GetStoreById;
using Inventory.Application.Features.Admin.Queries.GetStores;
using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;
using Inventory.Application.Features.Common.Dtos;
using Inventory.Application.Features.Inventory.Queries.GetFranchiseeStoreInventory;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.Admin;

[ApiController]
[Route("api/admin/stores")]
[Authorize(Roles = "Admin")]
public class AdminStoreController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminStoreController(IMediator mediator) => _mediator = mediator;

    /// <summary>Láº¥y danh sÃ¡ch táº¥t cáº£ stores (search + phÃ¢n trang)</summary>
    [HttpGet]
    public async Task<IActionResult> GetStores([FromQuery] AdminStoreSearchRequest request)
        => Ok(await _mediator.Send(new GetStoresQuery(request)));

    /// <summary>Task 2.7 â€” Táº¡o Store má»›i sau khi há»£p Ä‘á»“ng FullySigned</summary>
    [HttpPost]
    public async Task<IActionResult> CreateStore([FromBody] CreateStoreRequest request)
    {
        var result = await _mediator.Send(new CreateStoreCommand(User.GetUserId(), request));
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Task 2.8 â€” Cáº­p nháº­t giai Ä‘oáº¡n Store (Construction â†’ â€¦ â†’ Operational)</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStoreStatus(Guid id, [FromBody] UpdateStoreStatusRequest request)
        => Ok(await _mediator.Send(new UpdateStoreStatusCommand(id, request, User.GetUserId())));

    /// <summary>Láº¥y stores theo franchisee</summary>
    [HttpGet("franchisee/{franchiseeId:guid}")]
    public async Task<IActionResult> GetStoresByFranchisee(Guid franchiseeId, [FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetStoresByFranchiseeQuery(franchiseeId, request)));

    /// <summary>Get inventory of a specific store for Admin</summary>
    [HttpGet("{storeId:guid}/inventory")]
    public async Task<IActionResult> GetStoreInventory(Guid storeId, [FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetFranchiseeStoreInventoryQuery(storeId, request)));

    /// <summary>Äáº¿m sá»‘ stores Operational cá»§a má»™t franchisee â€” internal call tá»« Franchise service</summary>
    [AllowAnonymous]
    [HttpGet("franchisee/{franchiseeId:guid}/count-operational")]
    public async Task<IActionResult> CountOperationalStores(Guid franchiseeId)
        => Ok(await _mediator.Send(new CountOperationalStoresQuery(franchiseeId)));

    /// <summary>Validate store thuá»™c vá» franchisee â€” internal call tá»« Franchise service</summary>
    [AllowAnonymous]
    [HttpGet("{storeId:guid}/validate-ownership")]
    public async Task<IActionResult> ValidateStoreOwnership(Guid storeId, [FromQuery] Guid franchiseeId)
        => Ok(await _mediator.Send(new ValidateStoreOwnershipQuery(storeId, franchiseeId)));

    /// <summary>Láº¥y chi tiáº¿t store theo ID â€” internal call tá»« Franchise service</summary>
    [AllowAnonymous]
    [HttpGet("{storeId:guid}")]
    public async Task<IActionResult> GetStoreById(Guid storeId)
        => Ok(await _mediator.Send(new GetStoreByIdQuery(storeId)));
}


