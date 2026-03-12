using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.DTOs;
using PurchaseOrder.Application.Interface.Services;

namespace PurchaseOrder.API.Controllers
{
    [ApiController]
    [Route("api/admin/purchase-orders")]
    // [Authorize(Roles = "Admin")] // Uncomment when authentication is fully integrated
    public class AdminPurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public AdminPurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] AdminPOFilter filter)
        {
            var result = await _purchaseOrderService.GetPurchaseOrdersAsync(filter);
            return Ok(result);
        }

        // Test endpoint - Remove in production
        [HttpPost("test-create")]
        public async Task<IActionResult> CreateTestPurchaseOrder()
        {
            var createDto = new PurchaseOrder.Application.DTOs.CreatePurchaseOrderDto
            {
                FranchiseeId = Guid.NewGuid(),
                StoreId = Guid.NewGuid(),
                Note = "Test order for admin approval",
                Items = new List<PurchaseOrder.Application.DTOs.POItemCreateDto>
                {
                    new PurchaseOrder.Application.DTOs.POItemCreateDto
                    {
                        ProductVariantId = Guid.NewGuid(),
                        RequestedQuantity = 10,
                        UnitPrice = 150.00m
                    }
                }
            };

            await _purchaseOrderService.CreatePurchaseOrderAsync(createDto);
            return Ok(new { message = "Test purchase order created successfully" });
        }

        [HttpPatch("{id}/reject")]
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

        [HttpPatch("{id}/ship")]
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
        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> ApprovePurchaseOrder(Guid id, [FromBody] ApprovePurchaseOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // In reality, user ID comes from JWT context
                var adminUserId = Guid.NewGuid(); // Placeholder for development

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
    }
}
