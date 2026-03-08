using Franchise.Application.Dtos;
using Franchise.Application.Interface.Services;
using Microsoft.AspNetCore.Mvc;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/purchase-orders")]
    [ApiController]
    // [Authorize(Roles = "Franchisee")] // TODO: Enable when JWT auth is configured
    public class FranchiseePurchaseOrderController : ControllerBase
    {
        private readonly IFranchiseeService _service;

        public FranchiseePurchaseOrderController(IFranchiseeService service)
        {
            _service = service;
        }

        /// <summary>
        /// Task 3.7 — Franchisee tạo Purchase Order
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.CreatePurchaseOrderAsync(request, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("storeId") || result.Message.Contains("belongs"))
                    return Forbid();
                if (result.Message.Contains("Operational") || result.Message.Contains("items") || result.Message.Contains("quantity") || result.Message.Contains("product"))
                    return BadRequest(result);
                return BadRequest(result);
            }

            return CreatedAtAction(null, result);
        }

        /// <summary>
        /// Task 3.8 — Franchisee xem Purchase Order (list)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetPurchaseOrders([FromQuery] Guid? storeId, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var filter = new PurchaseOrderFilterDto
            {
                StoreId = storeId,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _service.GetPurchaseOrdersAsync(franchiseeId, filter);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.8 — Franchisee xem Purchase Order (detail)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPurchaseOrderById(Guid id)
        {
            // TODO: Get actual franchisee userId from JWT claims
            var franchiseeId = Guid.Empty; // Placeholder until auth is configured

            var result = await _service.GetPurchaseOrderByIdAsync(id, franchiseeId);
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found") || result.Message.Contains("belongs"))
                    return Forbid();
                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
