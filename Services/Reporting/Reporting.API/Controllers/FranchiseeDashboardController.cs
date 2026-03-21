using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;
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
    public async Task<IActionResult> GetDashboard()
    {
        var franchiseeId = User.GetFranchiseeId();  
        if (franchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.Unauthorized);

        return Ok(await _dashboardService.GetDashboardAsync(franchiseeId));
    }
}
