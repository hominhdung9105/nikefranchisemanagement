using Order.Application.DTOs;

namespace Order.Application.Interface.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto request, Guid storeId, Guid franchiseeId, Guid staffId);
        Task<OrderMetricsDto> GetStoreMetricsAsync(Guid storeId);
    }
}
