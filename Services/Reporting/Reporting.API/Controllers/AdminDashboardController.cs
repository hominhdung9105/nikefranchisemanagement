using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Reporting.API.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize(Roles = "Admin")]
public class AdminDashboardController : ControllerBase
{
    private readonly IAdminDashboardService _dashboardService;

    public AdminDashboardController(IAdminDashboardService dashboardService)
        => _dashboardService = dashboardService;

    /// <summary>Admin — dashboard tổng hợp royalty/fee và breakdown theo franchisee.</summary>
    [HttpGet]
    public async Task<IActionResult> GetDashboard([FromQuery] DashboardPeriodRequest request)
    {
        if (request.Months is < 1 or > 24)
            throw new ApiException(ResponseError.InvalidMonthsRange);

        return Ok(await _dashboardService.GetDashboardAsync(request.Months));
    }
}
