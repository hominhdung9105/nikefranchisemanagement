using Microsoft.AspNetCore.Mvc;
using Order.Application.Dtos.Orders;
using Order.Application.Interface.Services;
using System;
using System.Threading.Tasks;

namespace Order.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(
            IOrderService orderService,
            ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        /// <summary>
        /// Checkout - Create order from cart (CORE FLOW 1 - STEP 0-3)
        /// </summary>
        /// <remarks>
        /// This endpoint initiates the checkout process:
        /// 1. Validates cart and store
        /// 2. Creates order with snapshot data
        /// 3. Freezes cart
        /// 4. Publishes OrderPlaced event for stock reservation
        /// </remarks>
        [HttpPost("checkout")]
        [ProducesResponseType(typeof(CheckoutResponse), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            try
            {
                _logger.LogInformation("Checkout request received for customer {CustomerId}", request.CustomerId);
                
                var response = await _orderService.CheckoutAsync(request);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Checkout validation failed");
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Checkout failed for customer {CustomerId}", request.CustomerId);
                return StatusCode(500, new { error = "Checkout failed", details = ex.Message });
            }
        }

        /// <summary>
        /// Get order by ID
        /// </summary>
        [HttpGet("{orderId}")]
        [ProducesResponseType(typeof(OrderDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(Guid orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return NotFound(new { error = "Order not found" });

            return Ok(order);
        }

        /// <summary>
        /// Get orders by customer ID
        /// </summary>
        [HttpGet("customer/{customerId}")]
        [ProducesResponseType(typeof(List<OrderDto>), 200)]
        public async Task<IActionResult> GetByCustomerId(Guid customerId)
        {
            var orders = await _orderService.GetOrdersByCustomerIdAsync(customerId);
            return Ok(orders);
        }

        /// <summary>
        /// Get orders by store ID (for staff/manager)
        /// </summary>
        [HttpGet("store/{storeId}")]
        [ProducesResponseType(typeof(List<OrderDto>), 200)]
        public async Task<IActionResult> GetByStoreId(Guid storeId)
        {
            var orders = await _orderService.GetOrdersByStoreIdAsync(storeId);
            return Ok(orders);
        }

        /// <summary>
        /// Cancel order (before payment completed)
        /// </summary>
        /// <remarks>
        /// Can only cancel orders in Pending or PaymentPending status.
        /// Publishes OrderCancelled event to release reserved stock.
        /// </remarks>
        [HttpPost("{orderId}/cancel")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Cancel(Guid orderId, [FromBody] CancelOrderRequest request)
        {
            try
            {
                var success = await _orderService.CancelOrderAsync(orderId, request.UserId);
                if (!success)
                    return NotFound(new { error = "Order not found" });

                return Ok(new { message = "Order cancelled successfully" });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Cannot cancel order {OrderId}", orderId);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cancel order {OrderId}", orderId);
                return StatusCode(500, new { error = "Cancel failed", details = ex.Message });
            }
        }

        /// <summary>
        /// Update order status (for staff)
        /// </summary>
        [HttpPatch("{orderId}/status")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateStatus(Guid orderId, [FromBody] UpdateOrderStatusRequest request)
        {
            try
            {
                var success = await _orderService.UpdateOrderStatusAsync(orderId, request.Status);
                if (!success)
                    return NotFound(new { error = "Order not found" });

                return Ok(new { message = "Order status updated successfully" });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid status for order {OrderId}", orderId);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update status for order {OrderId}", orderId);
                return StatusCode(500, new { error = "Update failed", details = ex.Message });
            }
        }
    }

    public class CancelOrderRequest
    {
        public Guid UserId { get; set; }
        public string? Reason { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        public string Status { get; set; } = string.Empty;
        public string? Note { get; set; }
    }
}
