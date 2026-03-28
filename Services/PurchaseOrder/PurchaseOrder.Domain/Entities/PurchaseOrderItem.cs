namespace PurchaseOrder.Domain.Entities
{
    public class PurchaseOrderItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PurchaseOrderId { get; set; }

        // Cross-service reference to Product.ProductVariants (no physical FK)
        public Guid ProductVariantId { get; set; }

        // Snapshot product information at time of order
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;

        public int RequestedQuantity { get; set; }
        public int? ApprovedQuantity { get; set; }
        public int? ReceivedQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? Note { get; set; }

        // Navigation property
        public PurchaseOrder PurchaseOrder { get; set; } = null!;
    }
}
