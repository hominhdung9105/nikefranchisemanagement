using System;

namespace SupplyRequest.Domain.Entities
{
    public class SupplyRequestItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid RequestId { get; set; }
        
        // Cross-service reference to Product.ProductVariants (no physical FK)
        public Guid ProductVariantId { get; set; }
        
        public int RequestedQuantity { get; set; }
        public int? ApprovedQuantity { get; set; }
        public string? Note { get; set; }

        // Navigation property
        public SupplyRequest Request { get; set; } = null!;
    }
}
