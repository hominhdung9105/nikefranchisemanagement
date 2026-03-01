using System;

namespace Order.Domain.Entities
{
    public class CartItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CartId { get; set; }

        // Cross-service reference to Product.ProductVariants
        public Guid ProductVariantId { get; set; }

        public int Quantity { get; set; }

        // Snapshot data (Core Flow 1 - Step 0: Pre Validation)
        // These are captured when item added to cart to prevent price changes
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public Guid? PriceVersionId { get; set; }
        public Guid StoreId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public Cart Cart { get; set; } = null!;
    }
}
