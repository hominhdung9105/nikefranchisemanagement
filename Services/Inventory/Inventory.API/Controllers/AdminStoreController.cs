using Inventory.Application.DTOs;
using Inventory.Application.Interface.Services;
using Inventory.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/admin/stores")]
    [Authorize(Roles = "Admin")]
    public class AdminStoreController : ControllerBase
    {
        private readonly IAdminStoreService _service;

        public AdminStoreController(IAdminStoreService service)
        {
            _service = service;
        }

        /// <summary>
        /// Admin lấy danh sách tất cả các stores có tìm kiếm, phân trang
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStores([FromQuery] AdminStoreSearchRequest request)
        {
            var result = await _service.SearchStoresAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Task 2.7 — Admin tạo Store mới (sau khi hợp đồng FullySigned)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateStore([FromBody] CreateStoreRequest request)
        {
            // Get actual admin userId from JWT claims
            Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var adminId);

            var result = await _service.CreateStoreAsync(request, adminId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("already has"))
                    return Conflict(result);
                return BadRequest(result);
            }

            return CreatedAtAction(null, new { id = result.Data!.Id }, result);
        }

        /// <summary>
        /// Task 2.8 — Admin cập nhật giai đoạn Store
        /// (Construction → Finishing → Inspection → Operational; Operational ↔ Suspended; → Closed)
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStoreStatus(Guid id, [FromBody] UpdateStoreStatusRequest request)
        {
            // Get actual admin userId from JWT claims
            Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var adminId);

            var result = await _service.UpdateStoreStatusAsync(id, request, adminId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                if (result.Message.Contains("Invalid status transition"))
                    return BadRequest(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Get all stores for a specific franchisee
        /// </summary>
        [HttpGet("franchisee/{franchiseeId:guid}")]
        public async Task<IActionResult> GetStoresByFranchisee(Guid franchiseeId)
        {
            var result = await _service.GetStoresByFranchiseeAsync(franchiseeId);
            return Ok(result);
        }

        /// <summary>
        /// Count operational stores for a specific franchisee
        /// </summary>
        [HttpGet("franchisee/{franchiseeId:guid}/count-operational")]
        public async Task<IActionResult> CountOperationalStores(Guid franchiseeId)
        {
            var result = await _service.CountOperationalStoresByFranchiseeAsync(franchiseeId);
            return Ok(result);
        }

        /// <summary>
        /// Validate that a store belongs to a specific franchisee
        /// </summary>
        [HttpGet("{storeId:guid}/validate-ownership")]
        public async Task<IActionResult> ValidateStoreOwnership(Guid storeId, [FromQuery] Guid franchiseeId)
        {
            var result = await _service.ValidateStoreOwnershipAsync(storeId, franchiseeId);
            return Ok(result);
        }

        /// <summary>
        /// Get store details by ID
        /// </summary>
        [HttpGet("{storeId:guid}")]
        public async Task<IActionResult> GetStoreById(Guid storeId)
        {
            var result = await _service.GetStoreByIdAsync(storeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
