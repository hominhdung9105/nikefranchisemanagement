using Franchise.Application.Features.AdminFranchise.Queries.GetQuarterlyRevenueShare;
using Franchise.Application.Features.AdminFranchise.Queries.GetRoyaltySummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Security;

namespace Franchise.API.Controllers.Admin;

[ApiController]
[Route("api")]
public class AdminRoyaltyController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminRoyaltyController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/royalties/summary")]
    public async Task<IActionResult> GetAdminRoyaltySummary()
        => Ok(await _mediator.Send(new GetRoyaltySummaryQuery()));

    [InternalApiKey]
    [HttpGet("internal/royalties/summary")]
    public async Task<IActionResult> GetInternalRoyaltySummary()
        => Ok(await _mediator.Send(new GetRoyaltySummaryQuery()));

    [Authorize(Roles = "Admin")]
    [HttpGet("admin/revenue-share/quarterly")]
    public async Task<IActionResult> GetQuarterlyRevenueShare([FromQuery] int? year = null)
        => Ok(await _mediator.Send(new GetQuarterlyRevenueShareQuery(year)));
}
