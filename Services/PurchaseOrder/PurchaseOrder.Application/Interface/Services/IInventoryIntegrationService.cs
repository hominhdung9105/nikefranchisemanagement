namespace PurchaseOrder.Application.Interface.Services
{
    public interface IInventoryIntegrationService
    {
        Task<bool> AddStockAsync(Guid storeId, Guid purchaseOrderId, List<StockUpdateItem> items);
    }

    public class StockUpdateItem
    {
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }
    }
}
