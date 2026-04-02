using Inventory.Application.Features.Admin.Commands.CreateStore;
using Inventory.Application.Features.Admin.Commands.UpdateStoreStatus;
using Inventory.Application.Features.Admin.Queries.CountOperationalStores;
using Inventory.Application.Features.Admin.Queries.GetStoreById;
using Inventory.Application.Features.Admin.Queries.GetStores;
using Inventory.Application.Features.Admin.Queries.GetStoresByFranchisee;
using Inventory.Application.Features.Admin.Queries.ValidateStoreOwnership;
using Inventory.Application.Features.Common.Dtos;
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

    /// <summary>Lấy danh sách tất cả stores (search + phân trang)</summary>
    [HttpGet]
    public async Task<IActionResult> GetStores([FromQuery] AdminStoreSearchRequest request)
        => Ok(await _mediator.Send(new GetStoresQuery(request)));

    /// <summary>Task 2.7 — Tạo Store mới sau khi hợp đồng FullySigned</summary>
    [HttpPost]
    public async Task<IActionResult> CreateStore([FromBody] CreateStoreRequest request)
    {
        var result = await _mediator.Send(new CreateStoreCommand(User.GetUserId(), request));
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>Task 2.8 — Cập nhật giai đoạn Store (Construction → … → Operational)</summary>
    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStoreStatus(Guid id, [FromBody] UpdateStoreStatusRequest request)
        => Ok(await _mediator.Send(new UpdateStoreStatusCommand(id, request, User.GetUserId())));

    /// <summary>Lấy stores theo franchisee</summary>
    [HttpGet("franchisee/{franchiseeId:guid}")]
    public async Task<IActionResult> GetStoresByFranchisee(Guid franchiseeId, [FromQuery] PaginationRequest request)
        => Ok(await _mediator.Send(new GetStoresByFranchiseeQuery(franchiseeId, request)));

    /// <summary>Đếm số stores Operational của một franchisee — internal call từ Franchise service</summary>
    [AllowAnonymous]
    [HttpGet("franchisee/{franchiseeId:guid}/count-operational")]
    public async Task<IActionResult> CountOperationalStores(Guid franchiseeId)
        => Ok(await _mediator.Send(new CountOperationalStoresQuery(franchiseeId)));

    /// <summary>Validate store thuộc về franchisee — internal call từ Franchise service</summary>
    [AllowAnonymous]
    [HttpGet("{storeId:guid}/validate-ownership")]
    public async Task<IActionResult> ValidateStoreOwnership(Guid storeId, [FromQuery] Guid franchiseeId)
        => Ok(await _mediator.Send(new ValidateStoreOwnershipQuery(storeId, franchiseeId)));

    /// <summary>Lấy chi tiết store theo ID — internal call từ Franchise service</summary>
    [AllowAnonymous]
    [HttpGet("{storeId:guid}")]
    public async Task<IActionResult> GetStoreById(Guid storeId)
        => Ok(await _mediator.Send(new GetStoreByIdQuery(storeId)));
}
