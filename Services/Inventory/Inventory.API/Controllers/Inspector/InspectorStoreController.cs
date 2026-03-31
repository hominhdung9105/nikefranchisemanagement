using Inventory.Application.Features.Admin.Commands.AdvanceStoreStage;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;

namespace Inventory.API.Controllers.Inspector;

[ApiController]
[Route("api/inspector/stores")]
[Authorize(Roles = "Inspector")]
public class InspectorStoreController : ControllerBase
{
    private readonly IMediator _mediator;

    public InspectorStoreController(IMediator mediator) => _mediator = mediator;

    [HttpPost("{id:guid}/advance-stage")]
    public async Task<IActionResult> AdvanceStage(Guid id, [FromBody] AdvanceStoreStageRequest request)
        => Ok(await _mediator.Send(new AdvanceStoreStageCommand(id, User.GetUserId(), request.Note)));
}
