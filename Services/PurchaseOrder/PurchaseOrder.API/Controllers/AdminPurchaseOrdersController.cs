using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Services;
using System.Security.Claims;

namespace PurchaseOrder.API.Controllers
{
    [ApiController]
    [Route("api/admin/purchase-orders")]
    [Authorize(Roles = "Admin")]
    public class AdminPurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public AdminPurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        /// <summary>
        /// Admin xem danh sách tất cả Purchase Order (filter by status, franchisee, store, date).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] AdminPOFilter filter)
        {
            var result = await _purchaseOrderService.GetPurchaseOrdersAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Admin xem chi tiết một Purchase Order cụ thể.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPurchaseOrderById(Guid id)
        {
            var po = await _purchaseOrderService.GetByIdAsync(id);
            if (po == null)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            return Ok(po);
        }

        /// <summary>
        /// Admin duyệt Purchase Order → status: Approved.
        /// AdminUserId được lấy từ JWT claims.
        /// </summary>
        [HttpPatch("{id:guid}/approve")]
        public async Task<IActionResult> ApprovePurchaseOrder(Guid id, [FromBody] ApprovePurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var adminUserId = GetCurrentUserId();
            if (adminUserId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify admin from token." });

            try
            {
                var success = await _purchaseOrderService.ApprovePurchaseOrderAsync(id, request, adminUserId);
                if (!success)
                    return NotFound(new { message = $"Purchase Order {id} not found." });

                return Ok(new { message = "Purchase Order approved successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Admin từ chối Purchase Order → status: Rejected.
        /// </summary>
        [HttpPatch("{id:guid}/reject")]
        public async Task<IActionResult> RejectPurchaseOrder(Guid id, [FromBody] RejectPurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var success = await _purchaseOrderService.RejectPurchaseOrderAsync(id, request);
                if (!success)
                    return NotFound(new { message = $"Purchase Order {id} not found." });

                return Ok(new { message = "Purchase Order rejected successfully." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Admin đánh dấu đã gửi hàng → status: Shipped.
        /// </summary>
        [HttpPatch("{id:guid}/ship")]
        public async Task<IActionResult> ShipPurchaseOrder(Guid id)
        {
            try
            {
                var success = await _purchaseOrderService.ShipPurchaseOrderAsync(id);
                if (!success)
                    return NotFound(new { message = $"Purchase Order {id} not found." });

                return Ok(new { message = "Purchase Order shipped successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        // ─── JWT Claim Helpers ───────────────────────────────────────────────

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? User.FindFirst("sub")?.Value;
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}
