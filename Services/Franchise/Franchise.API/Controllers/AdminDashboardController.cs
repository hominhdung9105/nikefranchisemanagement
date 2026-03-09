using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/admin/dashboard")]
    [ApiController]
    // [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
    public class AdminDashboardController : ControllerBase
    {
        private readonly IAdminFranchiseService _service;

        public AdminDashboardController(IAdminFranchiseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 2.7 — Admin Dashboard thống kê
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var result = await _service.GetDashboardAsync();
            return Ok(result);
        }
    }
}
