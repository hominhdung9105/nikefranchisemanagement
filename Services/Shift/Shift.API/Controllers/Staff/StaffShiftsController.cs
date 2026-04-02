using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift.Application.Features.Shifts;
using Shared.Common.Extensions;

namespace Shift.API.Controllers.Staff;

[ApiController]
[Route("api/staff/shifts")]
[Authorize(Roles = "Staff")]
public class StaffShiftsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOwnShifts([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        return Ok(await mediator.Send(new GetStaffShiftsQuery(User.GetStoreId(), User.GetUserId(), from, to)));
    }
}
