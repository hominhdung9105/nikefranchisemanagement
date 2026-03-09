using System;

namespace Inventory.Domain.Entities
{
    public class StoreInventory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StoreId { get; set; }

        // Cross-service reference to Product.ProductVariants (no physical FK)
        public Guid ProductVariantId { get; set; }

        public int Quantity { get; set; } = 0;
        public int LowStockThreshold { get; set; } = 5;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// For optimistic concurrency control
        /// Prevents oversell when multiple POS registers sell simultaneously
        /// </summary>
        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        // Navigation property
        public Store Store { get; set; } = null!;
    }
}
