namespace PurchaseOrder.Application.Common.Interfaces.Services;

public interface IInventoryIntegrationService
{
    Task<bool> AddStockAsync(Guid storeId, Guid purchaseOrderId, List<StockUpdateItem> items);
    Task<StoreSnapshotDto?> GetStoreByIdAsync(Guid storeId, CancellationToken cancellationToken = default);
}

public class StockUpdateItem
{
    public Guid ProductVariantId { get; set; }
    public int Quantity { get; set; }
}

public class StoreSnapshotDto
{
    public Guid Id { get; set; }
    public Guid FranchiseeId { get; set; }
    public string Name { get; set; } = string.Empty;
}
