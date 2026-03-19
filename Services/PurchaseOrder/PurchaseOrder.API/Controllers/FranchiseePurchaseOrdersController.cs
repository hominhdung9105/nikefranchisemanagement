using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Services;
using System.Security.Claims;

namespace PurchaseOrder.API.Controllers
{
    [ApiController]
    [Route("api/franchisee/purchase-orders")]
    [Authorize(Roles = "Franchisee")]
    public class FranchiseePurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public FranchiseePurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        /// <summary>
        /// Franchisee tạo yêu cầu bổ sung hàng (Purchase Order request).
        /// FranchiseeId và StoreId được lấy từ JWT claims.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var franchiseeId = GetCurrentFranchiseeId();
            if (franchiseeId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify franchisee from token." });

            var storeId = request.StoreId != Guid.Empty ? request.StoreId : Guid.Empty;
            if (storeId == Guid.Empty)
                return BadRequest(new { message = "StoreId is required." });

            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "At least one item is required." });

            try
            {
                var result = await _purchaseOrderService.CreateByFranchiseeAsync(request, franchiseeId, storeId);
                return Created($"/api/franchisee/purchase-orders/{result.Id}", result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Franchisee xem toàn bộ lịch sử Purchase Order của mình (filter by status, date).
        /// FranchiseeId được lấy từ JWT claims.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] AdminPOFilter filter)
        {
            var franchiseeId = GetCurrentFranchiseeId();
            if (franchiseeId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify franchisee from token." });

            var result = await _purchaseOrderService.GetByFranchiseeAsync(franchiseeId, filter);
            return Ok(result);
        }

        /// <summary>
        /// Franchisee xem chi tiết một Purchase Order cụ thể.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPurchaseOrderById(Guid id)
        {
            var po = await _purchaseOrderService.GetByIdAsync(id);
            if (po == null)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            // Kiểm tra PO có thuộc franchisee này không
            var franchiseeId = GetCurrentFranchiseeId();
            if (po.FranchiseeId != franchiseeId)
                return StatusCode(403, new { message = "You are not authorized to view this purchase order." });

            return Ok(po);
        }

        // ─── JWT Claim Helpers ───────────────────────────────────────────────

        private Guid GetCurrentFranchiseeId()
        {
            var value = User.FindFirst("franchiseeId")?.Value;
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}
