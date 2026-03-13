using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Franchise.API.Controllers
{
    [Route("api/admin/site-inspections")]
    [ApiController]
    [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
    public class AdminSiteInspectionController : ControllerBase
    {
        private readonly IAdminFranchiseService _service;

        public AdminSiteInspectionController(IAdminFranchiseService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 2.1 — Danh sách kết quả khảo sát địa điểm
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetSiteInspections(
            [FromQuery] InspectionStatus? status,
            [FromQuery] string? region,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new SiteInspectionFilterDto
            {
                Status = status, 
                Region = region,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetSiteInspectionsAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Task 2.1 — Chi tiết kết quả khảo sát địa điểm
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSiteInspectionById(Guid id)
        {
            var result = await _service.GetSiteInspectionByIdAsync(id);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 2.2 — Admin duyệt địa điểm khảo sát
        /// </summary>
        [HttpPatch("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveSiteInspection(Guid id, [FromBody] ApproveSiteInspectionRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var adminId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _service.ApproveSiteInspectionAsync(id, adminId, request);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 2.3 — Admin từ chối địa điểm khảo sát
        /// </summary>
        [HttpPatch("{id}/reject")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectSiteInspection(Guid id, [FromBody] RejectSiteInspectionRequest request)
        {
            // TODO: Get actual admin userId from JWT claims chuatest
            var adminId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value); // Placeholder until auth is configured

            var result = await _service.RejectSiteInspectionAsync(id, adminId, request);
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
