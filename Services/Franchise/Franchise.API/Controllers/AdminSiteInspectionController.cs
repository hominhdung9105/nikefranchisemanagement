using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/admin/site-inspections")]
    [ApiController]
    // [Authorize(Roles = "Admin")] // TODO: Enable when JWT auth is configured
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
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new SiteInspectionFilterDto
            {
                Status = status,   // null → defaults to Pending inside service
                Region = region,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetSiteInspectionsAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Task 2.2 — Admin duyệt địa điểm khảo sát
        /// </summary>
        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> ApproveSiteInspection(Guid id, [FromBody] ApproveSiteInspectionRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var adminId = Guid.Empty; // Placeholder until auth is configured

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
        public async Task<IActionResult> RejectSiteInspection(Guid id, [FromBody] RejectSiteInspectionRequest request)
        {
            // TODO: Get actual admin userId from JWT claims
            var adminId = Guid.Empty; // Placeholder until auth is configured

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
