using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.ActivateUser;
using IAM.Application.Features.User.Commands.CreateStaff;
using IAM.Application.Features.User.Queries.GetStaffByFranchisee;
using IAM.Application.Features.User.Queries.GetStaffByStores;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IAM.API.Controllers.Internal;

[ApiController]
[Route("api/internal/users")]
public class InternalUsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public InternalUsersController(IMediator mediator) => _mediator = mediator;

    [HttpPost("staff/by-stores")]
    public async Task<IActionResult> GetStaffByStores([FromBody] StaffUserRequestDto request)
    {
        if (request.StoreIds == null || !request.StoreIds.Any())
            return BadRequest(new { message = "StoreIds cannot be empty" });

        var result = await _mediator.Send(new GetStaffByStoresQuery(request.StoreIds, request.Role));
        return Ok(result.Data ?? Array.Empty<StaffUserResponseDto>());
    }

    [HttpGet("franchisee/{franchiseeId:guid}/staff")]
    public async Task<IActionResult> GetStaffByFranchisee(Guid franchiseeId, [FromQuery] string? role = null)
    {
        var result = await _mediator.Send(new GetStaffByFranchiseeQuery(franchiseeId, role));
        return Ok(result.Data ?? Array.Empty<StaffUserResponseDto>());
    }

    [HttpPut("staff/{id:guid}")]
    public async Task<IActionResult> UpdateStaff(Guid id, [FromBody] UpdateStaffRequestDto request)
    {
        var result = await _mediator.Send(new IAM.Application.Features.User.Commands.UpdateStaff.UpdateStaffCommand(id, request));
        return result.Succeeded ? Ok(result) : BadRequest(result);
    }

    [HttpPost("staff")]
    public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequestDto request)
    {
        var result = await _mediator.Send(new CreateStaffCommand(request));
        return Created($"/api/internal/users/staff/{result.Data?.Id}", result.Data);
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
        => Ok(await _mediator.Send(new ActivateUserCommand(id)));

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
        => Ok(await _mediator.Send(new DeactivateUserCommand(id)));
}

