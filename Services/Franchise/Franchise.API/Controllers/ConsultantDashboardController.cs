using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Franchise.API.Controllers
{
    [Authorize(Roles = "Consultant")]
    [Route("api/consultant/dashboard")]
    [ApiController]
    public class ConsultantDashboardController : ControllerBase
    {
        private readonly IConsultantFranchiseService _consultantService;

        public ConsultantDashboardController(IConsultantFranchiseService consultantService)
        {
            _consultantService = consultantService;
        }

        /// <summary>
        /// Trang 4 — Consultant Dashboard: Xem thống kê tiến độ công việc
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = Guid.Empty;
            }

            var result = await _consultantService.GetDashboardStatsAsync(consultantId);
            return Ok(result);
        }
    }
}
