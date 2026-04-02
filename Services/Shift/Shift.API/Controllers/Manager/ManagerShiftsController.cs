using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shift.Application.Features.Shifts;
using Shared.Common.Extensions;

namespace Shift.API.Controllers.Manager;

[ApiController]
[Route("api/manager/shifts")]
[Authorize(Roles = "Manager")]
public class ManagerShiftsController(
    IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        return Ok(await mediator.Send(new GetStoreShiftsQuery(User.GetStoreId(), from, to)));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateShiftRequest request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new CreateShiftCommand(User.GetStoreId(), User.GetUserId(), request), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateShiftRequest request, CancellationToken cancellationToken)
    {
        return Ok(await mediator.Send(new UpdateShiftCommand(id, User.GetStoreId(), User.GetUserId(), request), cancellationToken));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        => Ok(await mediator.Send(new DeleteShiftCommand(id, User.GetStoreId()), cancellationToken));
}
