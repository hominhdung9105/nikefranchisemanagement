using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;

namespace Reporting.API.Controllers
{
    [ApiController]
    [Route("api/admin/dashboard")]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : ControllerBase
    {
        private readonly IAdminDashboardService _dashboardService;

        public AdminDashboardController(IAdminDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Admin xem dashboard tổng hợp:
        /// tổng royalty/fee thu được, breakdown theo từng franchisee.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var stats = await _dashboardService.GetDashboardAsync();
            return Ok(stats);
        }
    }
}
