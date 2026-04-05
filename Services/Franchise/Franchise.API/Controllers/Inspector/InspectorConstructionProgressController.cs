using Franchise.Application.Features.ConstructionProgress.Commands.CreateConstructionProgress;
using Franchise.Application.Features.ConstructionProgress.Commands.DeleteConstructionProgress;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Features.ConstructionProgress.Commands.UpdateConstructionProgress;
using Franchise.Application.Features.ConstructionProgress.Queries.GetProgressByStore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Franchise.API.Controllers.Inspector;

[ApiController]
[Route("api/inspector/construction-progress")]
[Authorize(Roles = "Inspector")]
public class InspectorConstructionProgressController : ControllerBase
{
    private readonly IMediator _mediator;

    public InspectorConstructionProgressController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateConstructionProgressRequest request)
    {
        var inspectorId = User.GetUserId();
        if (inspectorId == Guid.Empty)
            return BadRequest(ApiResponse<object>.Fail(ResponseError.Unauthorized));

        return Ok(await _mediator.Send(new CreateConstructionProgressCommand(inspectorId, request)));
    }

    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Update(Guid id, [FromForm] UpdateConstructionProgressRequest request)
    {
        var inspectorId = User.GetUserId();
        if (inspectorId == Guid.Empty)
            return BadRequest(ApiResponse<object>.Fail(ResponseError.Unauthorized));

        return Ok(await _mediator.Send(new UpdateConstructionProgressCommand(id, inspectorId, request)));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var inspectorId = User.GetUserId();
        if (inspectorId == Guid.Empty)
            return BadRequest(ApiResponse<object>.Fail(ResponseError.Unauthorized));

        return Ok(await _mediator.Send(new DeleteConstructionProgressCommand(id, inspectorId)));
    }

    [HttpGet("by-store/{storeId:guid}")]
    public async Task<IActionResult> GetByStore(Guid storeId)
    {
        return Ok(await _mediator.Send(new GetProgressByStoreQuery(storeId)));
    }
}
