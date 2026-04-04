using Microsoft.AspNetCore.Mvc;
using Profile.Domain.Enums;
using Shared.Common;
using Shared.Common.Dtos;
using Shared.Common.Extensions;
using Shared.Common.Security;

namespace Profile.API.Controllers.System;

[ApiController]
[Route("api/internal/profiles/statuses")]
[ServiceFilter(typeof(InternalApiKeyFilter))]
public class ProfileStatusesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAllStatuses()
        => Ok(ApiResponse<object>.Success(new
        {
            staffPositions = EnumStatusExtensions.ToStatusOptions<StaffPosition>()
        }));

    [HttpGet("staff-positions")]
    public IActionResult GetStaffPositions()
        => Ok(ApiResponse<List<StatusOptionDto>>.Success(
            EnumStatusExtensions.ToStatusOptions<StaffPosition>()));
}
