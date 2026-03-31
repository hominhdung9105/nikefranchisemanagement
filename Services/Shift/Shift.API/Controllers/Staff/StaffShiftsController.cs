using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift.Application.Common.Interfaces;
using Shift.Application.Features.Shifts;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Shift.API.Controllers.Staff;

[ApiController]
[Route("api/staff/shifts")]
[Authorize(Roles = "Staff")]
public class StaffShiftsController(IShiftRepository shiftRepository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOwnShifts([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        var storeId = User.GetStoreId();
        var userId = User.GetUserId();

        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        if (userId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        var shifts = await shiftRepository.GetByStaffAsync(storeId, userId, from, to);
        return Ok(ApiResponse<List<ShiftResponse>>.Success(shifts.Select(x => x.ToResponse()).ToList()));
    }
}
