using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order.Application.DTOs;
using Order.Application.Interface.Services;

namespace Order.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize(Roles = "Staff")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("metrics/{storeId:guid}")]
        public async Task<IActionResult> GetStoreMetrics(Guid storeId)
        {
            var result = await _orderService.GetStoreMetricsAsync(storeId);
            return Ok(result);
        }

        [HttpGet("franchisee/{franchiseeId:guid}/revenue")]
        public async Task<IActionResult> GetFranchiseeRevenue(Guid franchiseeId, [FromQuery] string period = "month")
        {
            try
            {
                var result = await _orderService.GetFranchiseeRevenueAsync(franchiseeId, period);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("franchisee/{franchiseeId:guid}/revenue/monthly")]
        public async Task<IActionResult> GetFranchiseeMonthlyRevenue(Guid franchiseeId, [FromQuery] int monthsBack = 6)
        {
            var result = await _orderService.GetFranchiseeMonthlyRevenueAsync(franchiseeId, monthsBack);
            return Ok(result);
        }

        [HttpGet("franchisee/{franchiseeId:guid}/revenue/by-store")]
        public async Task<IActionResult> GetFranchiseeRevenueByStore(Guid franchiseeId)
        {
            var result = await _orderService.GetFranchiseeRevenueByStoreAsync(franchiseeId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Extract from JWT Claims
                Guid.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var staffId);
                Guid.TryParse(User.FindFirst("storeId")?.Value, out var storeId);
                Guid.TryParse(User.FindFirst("franchiseeId")?.Value, out var franchiseeId);

                var response = await _orderService.CreateOrderAsync(request, storeId, franchiseeId, staffId);
                return Created($"/api/orders/{response.OrderId}", response);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An internal error occurred during checkout.", details = ex.Message });
            }
        }
    }
}
