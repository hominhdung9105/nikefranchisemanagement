using System;
using System.Collections.Generic;

namespace Order.Domain.Entities
{
    public class OrderItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }

        // Cross-service reference to Product.ProductVariants (no physical FK)
        public Guid ProductVariantId { get; set; }

        // Snapshot product information (at time of order) - Core Flow 1 Step 2
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        public int Quantity { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public decimal SubTotal { get; set; }

        // Navigation property
        public Order Order { get; set; } = null!;
        public ICollection<ReturnRequestItem> ReturnRequestItems { get; set; } = new List<ReturnRequestItem>();
    }
}
