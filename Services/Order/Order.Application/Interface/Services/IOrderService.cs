using Order.Application.Dtos.Orders;

namespace Order.Application.Interface.Services
{
    public interface IOrderService
    {
        Task<OrderDto?> GetOrderByIdAsync(Guid orderId);
        Task<List<OrderDto>> GetOrdersByStoreIdAsync(Guid storeId);
    }
}
