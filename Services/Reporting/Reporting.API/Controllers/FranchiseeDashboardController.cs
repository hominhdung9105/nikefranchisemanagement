using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Common.Interfaces.Services;

namespace Reporting.API.Controllers
{
    [ApiController]
    [Route("api/franchisee/dashboard")]
    [Authorize(Roles = "Franchisee")]
    public class FranchiseeDashboardController : ControllerBase
    {
        private readonly IFranchiseeDashboardService _dashboardService;

        public FranchiseeDashboardController(IFranchiseeDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Franchisee xem dashboard tổng hợp:
        /// doanh thu bán hàng (ngày/tuần/tháng), royalty đã trả, sản phẩm sắp hết hàng.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            // Lấy franchiseeId từ JWT claims
            Guid.TryParse(User.FindFirst("franchiseeId")?.Value, out var franchiseeId);

            if (franchiseeId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify franchisee from token." });

            var stats = await _dashboardService.GetDashboardAsync(franchiseeId);
            return Ok(stats);
        }
    }
}
