using Franchise.Application.Features.Inspector.Queries.GetInspectorDashboardStats;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;

namespace Franchise.API.Controllers.Inspector;

[ApiController]
[Route("api/inspector/dashboard")]
[Authorize(Roles = "Inspector")]
public class InspectorDashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public InspectorDashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {
        return Ok(await _mediator.Send(new GetInspectorDashboardStatsQuery(User.GetUserId())));
    }
}
