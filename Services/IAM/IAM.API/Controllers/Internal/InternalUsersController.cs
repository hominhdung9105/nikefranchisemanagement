using IAM.Application.Common.Interfaces.Services;
using IAM.Application.Features.Common.Dtos.UserDtos;
using IAM.Application.Features.User.Commands.ActivateUser;
using IAM.Application.Features.User.Commands.CreateStaff;
using IAM.Application.Features.User.Queries.GetStaffByFranchisee;
using IAM.Application.Features.User.Queries.GetStaffByStores;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Security;

namespace IAM.API.Controllers.Internal;

[ApiController]
[Route("api/internal/users")]
[InternalApiKey]
public class InternalUsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IProfileServiceClient _profileServiceClient;

    public InternalUsersController(IMediator mediator, IProfileServiceClient profileServiceClient)
    {
        _mediator = mediator;
        _profileServiceClient = profileServiceClient;
    }

    [HttpPost("staff/by-stores")]
    public async Task<IActionResult> GetStaffByStores([FromBody] StaffUserRequestDto request)
    {
        if (request.StoreIds == null || request.StoreIds.Count == 0)
            throw new ApiException(ResponseError.StoreIdsRequired);

        var page = request.Page > 0 ? request.Page : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : int.MaxValue;
        var pagination = new PaginationRequest { Page = page, PageSize = pageSize };
        var result = await _mediator.Send(new GetStaffByStoresQuery(request.StoreIds, request.Role, pagination));
        return Ok(result.Data?.Items ?? Array.Empty<StaffUserResponseDto>());
    }

    [HttpPost("store-membership/check")]
    public async Task<IActionResult> CheckStoreMembership([FromBody] InternalStoreMembershipCheckRequestDto request)
    {
        var isMember = request.StoreId != Guid.Empty
            && request.UserId != Guid.Empty
            && await _profileServiceClient.CheckStoreMembershipAsync(request.UserId, request.StoreId);

        return Ok(new InternalStoreMembershipCheckResponseDto
        {
            IsMember = isMember
        });
    }

    [HttpGet("franchisee/{franchiseeId:guid}/staff")]
    public async Task<IActionResult> GetStaffByFranchisee(
        Guid franchiseeId,
        [FromQuery] string? role = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = int.MaxValue)
    {
        var pagination = new PaginationRequest { Page = page, PageSize = pageSize };
        var result = await _mediator.Send(new GetStaffByFranchiseeQuery(franchiseeId, role, pagination));
        return Ok(result.Data?.Items ?? Array.Empty<StaffUserResponseDto>());
    }

    [HttpPut("staff/{id:guid}")]
    public async Task<IActionResult> UpdateStaff(Guid id, [FromBody] UpdateStaffRequestDto request)
        => Ok(await _mediator.Send(new IAM.Application.Features.User.Commands.UpdateStaff.UpdateStaffCommand(id, request)));

    [HttpPost("staff")]
    public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequestDto request)
    {
        var result = await _mediator.Send(new CreateStaffCommand(request));
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id)
        => Ok(await _mediator.Send(new ActivateUserCommand(id)));

    [HttpPost("{id:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(Guid id)
        => Ok(await _mediator.Send(new DeactivateUserCommand(id)));
}
