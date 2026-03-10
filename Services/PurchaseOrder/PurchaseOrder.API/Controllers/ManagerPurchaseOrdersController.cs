using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Services;

namespace PurchaseOrder.API.Controllers
{
    [ApiController]
    [Route("api/manager/purchase-orders")]
    // [Authorize(Roles = "Manager")] // Uncomment when auth is integrated
    public class ManagerPurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public ManagerPurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        /// <summary>
        /// Trang 18, 19 — Manager: Xem danh sách PO đang chờ nhận hàng
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] AdminPOFilter filter)
        {
            var result = await _purchaseOrderService.GetPurchaseOrdersAsync(filter);
            return Ok(result);
        }

        [HttpPatch("{id}/deliver")]
        public async Task<IActionResult> DeliverPurchaseOrder(Guid id, [FromBody] DeliverPurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // In reality, get User.Claims or JWT context for StoreId
                var managerStoreId = Guid.NewGuid(); // Placeholder for development
                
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
                // Task specifies 403 Forbidden for wrong store
                return StatusCode(403, new { message = ex.Message }); 
            }
            catch (Exception ex)
            {
                // Re-throw or handle Inventory Service cross-api errors (downstream errors)
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
