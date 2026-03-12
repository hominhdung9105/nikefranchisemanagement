using PurchaseOrder.Domain.Enums;
using POEntity = PurchaseOrder.Domain.Entities.PurchaseOrder;

namespace PurchaseOrder.Application.Interface.Repositories
{
    public interface IPurchaseOrderRepository
    {
        Task<(IEnumerable<POEntity> Items, int TotalCount)> GetPurchaseOrdersAsync(
            Guid? franchiseeId, 
            Guid? storeId, 
            PurchaseOrderStatus? status, 
            DateTime? fromDate, 
            DateTime? toDate, 
            int page, 
            int pageSize);

        Task<POEntity?> GetByIdAsync(Guid id);
        
        Task AddAsync(POEntity purchaseOrder);
        Task UpdateAsync(POEntity purchaseOrder);
    }
}
