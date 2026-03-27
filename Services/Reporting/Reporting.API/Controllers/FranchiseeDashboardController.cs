using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;
using Reporting.Application.Features.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace Reporting.API.Controllers;

[ApiController]
[Route("api/franchisee/dashboard")]
[Authorize(Roles = "Franchisee")]
public class FranchiseeDashboardController : ControllerBase
{
    private readonly IFranchiseeDashboardService _dashboardService;

    public FranchiseeDashboardController(IFranchiseeDashboardService dashboardService)
        => _dashboardService = dashboardService;

    /// <summary>Franchisee — dashboard doanh thu, royalty và sản phẩm sắp hết hàng.</summary>
    [HttpGet]
    public async Task<IActionResult> GetDashboard([FromQuery] DashboardPeriodRequest request)
    {
        var franchiseeId = User.GetFranchiseeId();  
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        if (request.Months is < 1 or > 24)
            throw new ApiException(ResponseError.InvalidMonthsRange);

        return Ok(await _dashboardService.GetDashboardAsync(franchiseeId, request.Months));
    }
}
