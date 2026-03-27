using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Reporting.API.Controllers;

[ApiController]
[Route("api/manager/dashboard")]
[Authorize(Roles = "Manager")]
public class ManagerDashboardController : ControllerBase
{
    private readonly IManagerDashboardService _dashboardService;

    public ManagerDashboardController(IManagerDashboardService dashboardService)
        => _dashboardService = dashboardService;

    /// <summary>Manager — dashboard doanh thu store, sản phẩm low-stock và PO pending.</summary>
    [HttpGet]
    public async Task<IActionResult> GetDashboard([FromQuery] DashboardPeriodRequest request)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        if (request.Months is < 1 or > 24)
            throw new ApiException(ResponseError.InvalidMonthsRange);

        return Ok(await _dashboardService.GetDashboardStatsAsync(storeId, request.Months));
    }
}
