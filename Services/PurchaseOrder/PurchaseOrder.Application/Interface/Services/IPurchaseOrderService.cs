using PurchaseOrder.Application.DTOs;

namespace PurchaseOrder.Application.Interface.Services
{
    public interface IPurchaseOrderService
    {
        Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersAsync(AdminPOFilter filter);
        Task<List<PendingDeliveryPODto>> GetPendingShippedByStoreAsync(Guid storeId);
        Task<bool> RejectPurchaseOrderAsync(Guid id, RejectPurchaseOrderDto request);
        Task<bool> ShipPurchaseOrderAsync(Guid id);
        
        Task<bool> ApprovePurchaseOrderAsync(Guid id, ApprovePurchaseOrderDto request, Guid adminUserId);
        Task<bool> DeliverPurchaseOrderAsync(Guid id, DeliverPurchaseOrderDto request, Guid managerStoreId);
        Task CreatePurchaseOrderAsync(DTOs.CreatePurchaseOrderDto createDto);
    }
}
