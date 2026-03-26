using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.ActivateUser;
using IAM.Application.Features.User.Commands.CreateStaff;
using IAM.Application.Features.User.Queries.GetStaffByFranchisee;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace IAM.API.Controllers;

[Route("api/franchisee/staff")]
[ApiController]
[Authorize(Roles = "Franchisee")]
public class FranchiseeStaffController : ControllerBase
{
    private readonly IMediator _mediator;

    public FranchiseeStaffController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetMyStaff(
        [FromQuery] string? role = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var franchiseeId = User.GetFranchiseeId();
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        return Ok(await _mediator.Send(new GetStaffByFranchiseeQuery(franchiseeId, role, page, pageSize)));
    }

    [HttpPost]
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
        return Created($"/api/franchisee/staff/{result.Data?.Id}", result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateStaff(Guid id, [FromBody] UpdateStaffRequestDto request)
        => Ok(await _mediator.Send(new IAM.Application.Features.User.Commands.UpdateStaff.UpdateStaffCommand(id, request)));

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
        => Ok(await _mediator.Send(new ActivateUserCommand(id)));

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
        => Ok(await _mediator.Send(new DeactivateUserCommand(id)));
}
