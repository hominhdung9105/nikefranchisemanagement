using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;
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
    public async Task<IActionResult> GetDashboard()
        => Ok(await _dashboardService.GetDashboardAsync());
}
