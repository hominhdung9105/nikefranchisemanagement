using MediatR;
using Microsoft.AspNetCore.Mvc;
using Profile.Application.Features.Common.Dtos;
using Profile.Application.Features.Profile;
using Shared.Common.Security;

namespace Profile.API.Controllers.Internal;

[ApiController]
[Route("api/internal/profiles")]
[InternalApiKey]
public class InternalProfilesController : ControllerBase
{
    private readonly IMediator _mediator;

    public InternalProfilesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("summaries/by-user-ids")]
    public async Task<IActionResult> GetSummaries([FromBody] ProfileSummaryBatchRequestDto request)
    {
        var response = await _mediator.Send(new GetProfileSummariesByUserIdsQuery(request.UserIds));
        return Ok(response.Data ?? new List<ProfileSummaryDto>());
    }

    [HttpPost("staff/by-stores")]
    public async Task<IActionResult> GetStaffByStores([FromBody] StaffProfileSearchRequestDto request)
    {
        var response = await _mediator.Send(new GetStaffByStoreIdsQuery(request.StoreIds ?? new List<Guid>()));
        return Ok(response.Data ?? new List<StaffProfileResponseDto>());
    }

    [HttpGet("franchisee/{franchiseeId:guid}/staff")]
    public async Task<IActionResult> GetStaffByFranchisee(Guid franchiseeId)
    {
        var response = await _mediator.Send(new GetStaffByFranchiseeQuery(franchiseeId));
        return Ok(response.Data ?? new List<StaffProfileResponseDto>());
    }

    [HttpPost("store-membership/check")]
    public async Task<IActionResult> CheckStoreMembership([FromBody] StoreMembershipCheckRequestDto request)
    {
        var response = await _mediator.Send(new CheckStoreMembershipQuery(request.UserId, request.StoreId));
        return Ok(response.Data ?? new StoreMembershipCheckResponseDto());
    }

    [HttpGet("consultants/{consultantId:guid}")]
    public async Task<IActionResult> GetConsultantProfile(Guid consultantId)
    {
        var response = await _mediator.Send(new GetConsultantProfileQuery(consultantId));
        if (response.Data == null)
        {
            return NotFound();
        }

        return Ok(response.Data);
    }

    [HttpGet("consultants/active")]
    public async Task<IActionResult> GetActiveConsultants([FromQuery] string region)
    {
        var response = await _mediator.Send(new GetActiveConsultantProfilesByRegionQuery(region));
        return Ok(response.Data ?? new List<ConsultantProfileResponseDto>());
    }

    [HttpPost("staff")]
    public async Task<IActionResult> UpsertStaffProfile([FromBody] StaffProfileCreateRequestDto request)
        => Ok(await _mediator.Send(new CreateStaffProfileCommand(request)));

    [HttpPut("staff/{userId:guid}")]
    public async Task<IActionResult> UpdateStaffProfile(Guid userId, [FromBody] StaffProfileUpdateRequestDto request)
        => Ok(await _mediator.Send(new UpdateStaffProfileCommand(userId, request)));

    [HttpPost("franchisees")]
    public async Task<IActionResult> UpsertFranchiseeProfile([FromBody] FranchiseeProfileUpsertRequestDto request)
        => Ok(await _mediator.Send(new UpsertFranchiseeProfileCommand(request)));

    [HttpPut("franchisees/{franchiseeId:guid}/store")]
    public async Task<IActionResult> LinkFranchiseeStore(Guid franchiseeId, [FromBody] FranchiseeStoreLinkRequestDto request)
        => Ok(await _mediator.Send(new LinkFranchiseeStoreCommand(franchiseeId, request)));

    [HttpGet("inspectors/active")]
    public async Task<IActionResult> GetActiveInspectors([FromQuery] string region)
    {
        var response = await _mediator.Send(new GetActiveInspectorProfilesByRegionQuery(region));
        return Ok(response.Data ?? new List<InspectorProfileResponseDto>());
    }
}
