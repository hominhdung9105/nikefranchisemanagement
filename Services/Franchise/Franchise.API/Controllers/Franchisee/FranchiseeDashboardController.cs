using Shared.Common.Extensions;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/dashboard")]
    [ApiController]
    [Authorize(Roles = "Franchisee")]
    public class FranchiseeDashboardController : ControllerBase
    {
        private readonly IFranchiseeService _service;

        public FranchiseeDashboardController(IFranchiseeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 3.3 — Franchisee Dashboard thống kê
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = User.GetUserId();

            var result = await _service.GetDashboardAsync(franchiseeId);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}


