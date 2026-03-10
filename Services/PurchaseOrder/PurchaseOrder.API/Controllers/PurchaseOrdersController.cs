using Microsoft.AspNetCore.Mvc;
using PurchaseOrder.Application.Interface.Services;

namespace PurchaseOrder.API.Controllers
{
    [ApiController]
    [Route("api/purchase-orders")]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IPurchaseOrderService _purchaseOrderService;

        public PurchaseOrdersController(IPurchaseOrderService purchaseOrderService)
        {
            _purchaseOrderService = purchaseOrderService;
        }

        [HttpGet("store/{storeId:guid}/pending")]
        public async Task<IActionResult> GetPendingByStore(Guid storeId)
        {
            var result = await _purchaseOrderService.GetPendingShippedByStoreAsync(storeId);
            return Ok(result);
        }
    }
}
