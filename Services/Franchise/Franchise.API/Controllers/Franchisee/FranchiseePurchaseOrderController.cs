//using Shared.Common.Extensions;
//using Franchise.Application.Features.Common.Dtos;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Authorization;
//using MediatR;
//using Franchise.Application.Features.Franchisee.Commands.CreatePurchaseOrder;
//using Franchise.Application.Features.Franchisee.Queries.GetFranchiseePurchaseOrders;

//namespace Franchise.API.Controllers
//{
//    [Route("api/franchisee/purchase-orders")]
//    [ApiController]
//    [Authorize(Roles = "Franchisee")]
//    public class FranchiseePurchaseOrderController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public FranchiseePurchaseOrderController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        /// <summary>
//        /// Task 3.7 — Franchisee tạo Purchase Order
//        /// </summary>
//        [HttpPost]
//        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderRequest request)
//        {
//            var franchiseeId = User.GetFranchiseeId();

//            var result = await _mediator.Send(new CreatePurchaseOrderCommand(franchiseeId, request));
//            if (!result.Succeeded)
//            {
//                if (result.Message.Contains("storeId") || result.Message.Contains("belongs")) return Forbid();
//                if (result.Message.Contains("Operational") || result.Message.Contains("items") || result.Message.Contains("quantity") || result.Message.Contains("product")) return BadRequest(result);

//                return BadRequest(result);
//            }

//            return CreatedAtAction(null, result);
//        }

//        /// <summary>
//        /// Task 3.8 — Franchisee xem Purchase Order (list)
//        /// </summary>
//        [HttpGet]
//        public async Task<IActionResult> GetPurchaseOrders([FromQuery] Guid? storeId, [FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
//        {
//            var franchiseeId = User.GetFranchiseeId();

//            var filter = new PurchaseOrderFilterDto
//            {
//                StoreId = storeId,
//                Status = status,
//                Page = page,
//                PageSize = pageSize
//            };

//            var result = await _mediator.Send(new GetFranchiseePurchaseOrdersQuery(franchiseeId, filter));
//            if (!result.Succeeded)
//            {
//                return BadRequest(result);
//            }

//            return Ok(result);
//        }

//        /// <summary>
//        /// Task 3.8 — Franchisee xem Purchase Order (detail)
//        /// </summary>
//        [HttpGet("{id}")]
//        public async Task<IActionResult> GetPurchaseOrderById(Guid id)
//        {
//            var franchiseeId = User.GetFranchiseeId();

//            var result = await _mediator.Send(new GetFranchiseePurchaseOrderByIdQuery(id, franchiseeId));
//            if (!result.Succeeded)
//            {
//                if (result.Message.Contains("not found") || result.Message.Contains("belongs")) return Forbid();

//                return BadRequest(result);
//            }

//            return Ok(result);
//        }
//    }
//}
