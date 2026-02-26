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
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public Cart Cart { get; set; } = null!;
    }
}
