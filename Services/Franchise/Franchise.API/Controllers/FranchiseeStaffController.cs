using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/staff")]
    [ApiController]
    // [Authorize(Roles = "Franchisee")] // TODO: Enable when JWT auth is configured
    public class FranchiseeStaffController : ControllerBase
    {
        private readonly IFranchiseeService _service;

        public FranchiseeStaffController(IFranchiseeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 3.5 — Franchisee tạo tài khoản Manager / Staff
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequest request)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.CreateStaffAsync(request, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("storeId") || result.Message.Contains("belongs"))
                    return Forbid();
                if (result.Message.Contains("Operational") || result.Message.Contains("role"))
                    return BadRequest(result);
                if (result.Message.Contains("exists") || result.Message.Contains("email"))
                    return Conflict(result);
                return BadRequest(result);
            }

            return CreatedAtAction(null, result);
        }

        /// <summary>
        /// Task 3.6 — Franchisee xem danh sách nhân sự
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStaff(
            [FromQuery] Guid? storeId,
            [FromQuery] string? role,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var filter = new StaffFilterDto
            {
                StoreId = storeId,
                Role = role,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetStaffAsync(franchiseeId, filter);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.6 — Franchisee vô hiệu hóa nhân sự
        /// </summary>
        [HttpPatch("{userId}/toggle-status")]
        public async Task<IActionResult> ToggleStaffStatus(Guid userId)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.ToggleStaffStatusAsync(userId, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("belongs") || result.Message.Contains("staff"))
                    return Forbid();
                if (result.Message.Contains("yourself"))
                    return BadRequest(result);
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
