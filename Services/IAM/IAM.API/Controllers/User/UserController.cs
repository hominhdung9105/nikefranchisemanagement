using IAM.Application.Features.Common.Dtos.RoleDtos;
using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.ActivateUser;
using IAM.Application.Features.User.Commands.AssignRoles;
using IAM.Application.Features.User.Commands.CreateStaff;
using IAM.Application.Features.User.Queries.GetAllUsers;
using IAM.Application.Features.User.Queries.GetStaffByFranchisee;
using IAM.Application.Features.User.Queries.GetStaffByStores;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace IAM.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        => Ok(await _mediator.Send(new GetAllUsersQuery(page, pageSize)));

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
        => Ok(await _mediator.Send(new ActivateUserCommand(id)));

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
        => Ok(await _mediator.Send(new DeactivateUserCommand(id)));

    [HttpPost("{id:guid}/lock")]
    public async Task<IActionResult> Lock(Guid id)
        => Ok(await _mediator.Send(new LockUserCommand(id)));

    [HttpPost("{id:guid}/roles")]
    public async Task<IActionResult> AssignRoles(Guid id, [FromBody] AssignRolesRequestDto request)
        => Ok(await _mediator.Send(new AssignRolesCommand(id, request)));

    [HttpPost("staff/by-stores")]
    public async Task<IActionResult> GetStaffByStores([FromBody] StaffUserRequestDto request)
    {
        if (request.StoreIds == null || request.StoreIds.Count == 0)
            throw new ApiException(ResponseError.StoreIdsRequired);

        return Ok(await _mediator.Send(new GetStaffByStoresQuery(request.StoreIds, request.Role, request.Page, request.PageSize)));
    }

    [HttpGet("store/{storeId:guid}/staff")]
    [Authorize(Roles = "Admin,Franchisee")]
    public async Task<IActionResult> GetStaffByStore(
        Guid storeId,
        [FromQuery] string? role = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
        => Ok(await _mediator.Send(new GetStaffByStoresQuery(new List<Guid> { storeId }, role, page, pageSize)));

    [HttpPost("staff")]
    [Authorize(Roles = "Franchisee")]
    public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequestDto request)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeStoreNotSynced);

        request.FranchiseeId = franchiseeId;
        request.StoreId = storeId;

        var result = await _mediator.Send(new CreateStaffCommand(request));
        return Created($"/api/user/{result.Data?.Id}", result);
    }

    [HttpPut("staff/{id:guid}")]
    [Authorize(Roles = "Franchisee,Admin")]
    public async Task<IActionResult> UpdateStaff(Guid id, [FromBody] UpdateStaffRequestDto request)
        => Ok(await _mediator.Send(new IAM.Application.Features.User.Commands.UpdateStaff.UpdateStaffCommand(id, request)));

    [HttpGet("franchisee/{franchiseeId:guid}/staff")]
    [Authorize(Roles = "Franchisee,Admin")]
    public async Task<IActionResult> GetStaffByFranchisee(
        Guid franchiseeId,
        [FromQuery] string? role = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
        => Ok(await _mediator.Send(new GetStaffByFranchiseeQuery(franchiseeId, role, page, pageSize)));
}
