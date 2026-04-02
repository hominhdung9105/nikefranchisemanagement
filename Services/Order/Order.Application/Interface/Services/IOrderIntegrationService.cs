namespace Order.Application.Interface.Services
{
    public interface IOrderIntegrationService
    {
        Task<decimal> GetActiveFranchiseeRoyaltyRateAsync(Guid franchiseeId);
        Task<InventoryDeductionResult> DeductInventoryAndCreateTransactionAsync(
            Guid storeId,
            List<InventoryDeductItem> items,
            Guid? referenceId = null,
            string? referenceType = null);
        Task<bool> SubmitRoyaltyTransactionAsync(Guid franchiseeId, Guid orderId, decimal royaltyFee, string period);
        Task<ProductSnapshot?> GetProductSnapshotAsync(Guid productVariantId);
        Task<bool> RestoreInventoryAsync(Guid storeId, Guid userId, List<InventoryDeductItem> items);
    }

    public class InventoryDeductionResult
    {
        public bool Success { get; set; }
        public bool IsVersionConflict { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class InventoryDeductItem
    {
        public Guid ProductVariantId { get; set; }
        public int Quantity { get; set; }
        public byte[]? RowVersion { get; set; }
    }

    public class ProductSnapshot
    {
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }
}
