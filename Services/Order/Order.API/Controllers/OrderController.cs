//using Microsoft.AspNetCore.Mvc;
//using Order.Application.Dtos.Orders;
//using Order.Application.Interface.Services;

//namespace Order.API.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class OrderController : ControllerBase
//    {
//        private readonly IOrderService _orderService;
//        private readonly ILogger<OrderController> _logger;

//        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
//        {
//            _orderService = orderService;
//            _logger = logger;
//        }

//        [HttpGet("{id:guid}")]
//        public async Task<IActionResult> GetById(Guid id)
//        {
//            var result = await _orderService.GetOrderByIdAsync(id);
//            return result is null ? NotFound() : Ok(result);
//        }

//        [HttpGet("store/{storeId:guid}")]
//        public async Task<IActionResult> GetByStoreId(Guid storeId)
//        {
//            var result = await _orderService.GetOrdersByStoreIdAsync(storeId);
//            return Ok(result);
//        }
//    }
//}