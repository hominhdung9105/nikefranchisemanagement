using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchise/applications")]
    [ApiController]
    [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
    public class AdminFranchiseApplicationController : ControllerBase
    {
        private readonly IAdminFranchiseService _service;

        public AdminFranchiseApplicationController(IAdminFranchiseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lấy danh sách tất cả trạng thái hồ sơ (ApplicationStatus)
        /// </summary>
        [HttpGet("statuses")]
        [AllowAnonymous]
        public IActionResult GetStatuses()
        {
            var statuses = Enum.GetValues<ApplicationStatus>()
                .Select(s => new { value = (int)s, name = s.ToString() });

            return Ok(statuses);
        }

        /// <summary>
        /// Task 2.1 — Lấy danh sách hồ sơ đăng ký
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetApplications(
            [FromQuery] ApplicationStatus? status,
            [FromQuery] string? region,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new ApplicationFilterDto
            {
                Status = status,
                Region = region,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetApplicationsAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Task 2.2 — Xem chi tiết hồ sơ
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplicationById(Guid id)
        {
            var result = await _service.GetApplicationByIdAsync(id);
            if (!result.Succeeded)
                return NotFound(result);

            return Ok(result);
        }

        /// <summary>
        /// Task 2.3 — Duyệt hồ sơ (Approve)
        /// </summary>
        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> ApproveApplication(Guid id)
        {
            // TODO: Get actual admin userId from JWT claims
            var reviewedBy = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value); 

            var result = await _service.ApproveApplicationAsync(id, reviewedBy);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 2.4 — Từ chối hồ sơ (Reject)
        /// </summary>
        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectApplication(Guid id, [FromBody] RejectApplicationRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var reviewedBy = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value); // Placeholder until auth is configured

            var result = await _service.RejectApplicationAsync(id, reviewedBy, request);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                if (result.Message.Contains("required"))
                    return BadRequest(result);
                return Conflict(result);
            }

            return Ok(result);
        }
    }
}
