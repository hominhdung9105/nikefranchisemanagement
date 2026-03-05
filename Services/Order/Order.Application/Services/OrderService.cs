using Order.Application.Dtos.Orders;
using Order.Application.Interface.Services;
using Order.Application.Interface.Repositories;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Order.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IUnitOfWork unitOfWork,
            ILogger<OrderService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<OrderDto?> GetOrderByIdAsync(Guid orderId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
            if (order == null) return null;
            return MapToDto(order);
        }

        public async Task<List<OrderDto>> GetOrdersByStoreIdAsync(Guid storeId)
        {
            var orders = await _unitOfWork.Orders.GetOrdersByStoreIdAsync(storeId);
            return orders.Select(MapToDto).ToList();
        }

        private OrderDto MapToDto(Domain.Entities.Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                OrderCode = order.Code,
                StoreId = order.StoreId,
                FranchiseeId = order.FranchiseeId,
                OrderType = order.OrderType.ToString(),
                Status = order.Status.ToString(),
                PaymentMethod = order.PaymentMethod.ToString(),
                PaymentStatus = order.PaymentStatus.ToString(),
                SubTotal = order.SubTotal,
                DiscountAmount = order.DiscountAmount,
                TotalAmount = order.TotalAmount,
                RoyaltyRate = order.RoyaltyRate,
                RoyaltyFee = order.RoyaltyFee,
                NetRevenue = order.NetRevenue,
                CreatedBy = order.CreatedBy,
                Note = order.Note,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductVariantId = item.ProductVariantId,
                    ProductName = item.ProductName,
                    SKU = item.SKU,
                    Color = item.Color,
                    Size = item.Size,
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    SubTotal = item.SubTotal
                }).ToList()
            };
        }
    }
}
