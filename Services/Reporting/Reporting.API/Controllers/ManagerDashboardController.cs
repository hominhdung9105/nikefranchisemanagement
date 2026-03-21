using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;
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
    public async Task<IActionResult> GetDashboard()
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        return Ok(await _dashboardService.GetDashboardStatsAsync(storeId));
    }
}
