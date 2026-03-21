using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;

namespace Reporting.API.Controllers
{
    [ApiController]
    [Route("api/manager/dashboard")]
    [Authorize(Roles = "Manager")]
    public class ManagerDashboardController : ControllerBase
    {
        private readonly IManagerDashboardService _dashboardService;

        public ManagerDashboardController(IManagerDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            if (!Guid.TryParse(User.FindFirst("storeId")?.Value, out var storeId))
                return Unauthorized(new { message = "Cannot identify store from token." });

            var stats = await _dashboardService.GetDashboardStatsAsync(storeId);
            return Ok(stats);
        }
    }
}
