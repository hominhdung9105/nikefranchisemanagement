using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Services;
using System.Security.Claims;

namespace PurchaseOrder.API.Controllers
{
    [ApiController]
    [Route("api/manager/purchase-orders")]
    [Authorize(Roles = "Manager")]
    public class ManagerPurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public ManagerPurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        /// <summary>
        /// Manager tạo yêu cầu bổ sung hàng (Purchase Order request) cho store của mình.
        /// StoreId và FranchiseeId được lấy từ JWT claims.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var storeId = GetCurrentStoreId();
            if (storeId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify store from token." });

            var franchiseeId = GetCurrentFranchiseeId();

            if (request.Items == null || request.Items.Count == 0)
                return BadRequest(new { message = "At least one item is required." });

            try
            {
                var result = await _purchaseOrderService.CreateByFranchiseeAsync(request, franchiseeId, storeId);
                return Created($"/api/manager/purchase-orders/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Manager xem danh sách Purchase Order của store mình (filter theo storeId từ JWT).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] AdminPOFilter filter)
        {
            // Manager chỉ thấy PO của store mình
            var storeId = GetCurrentStoreId();
            if (storeId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify store from token." });

            filter.StoreId = storeId;

            var result = await _purchaseOrderService.GetPurchaseOrdersAsync(filter);
            return Ok(result);
        }

        /// <summary>
        /// Manager xem chi tiết một Purchase Order cụ thể.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetPurchaseOrderById(Guid id)
        {
            var po = await _purchaseOrderService.GetByIdAsync(id);
            if (po == null)
                return NotFound(new { message = $"Purchase Order {id} not found." });

            // Kiểm tra PO có thuộc store của manager này không
            var storeId = GetCurrentStoreId();
            if (po.StoreId != storeId)
                return StatusCode(403, new { message = "You are not authorized to view this purchase order." });

            return Ok(po);
        }

        /// <summary>
        /// Manager xác nhận đã nhận hàng → tự động cộng số lượng vào kho (gọi Inventory Service).
        /// </summary>
        [HttpPatch("{id:guid}/deliver")]
        public async Task<IActionResult> DeliverPurchaseOrder(Guid id, [FromBody] DeliverPurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var managerStoreId = GetCurrentStoreId();
            if (managerStoreId == Guid.Empty)
                return Unauthorized(new { message = "Cannot identify store from token." });

            try
            {
                var success = await _purchaseOrderService.DeliverPurchaseOrderAsync(id, request, managerStoreId);
                if (!success)
                    return NotFound(new { message = $"Purchase Order {id} not found." });

                return Ok(new { message = "Purchase Order delivered and stock updated." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // ─── JWT Claim Helpers ───────────────────────────────────────────────

        private Guid GetCurrentStoreId()
        {
            var value = User.FindFirst("storeId")?.Value;
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }

        private Guid GetCurrentFranchiseeId()
        {
            var value = User.FindFirst("franchiseeId")?.Value;
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}
