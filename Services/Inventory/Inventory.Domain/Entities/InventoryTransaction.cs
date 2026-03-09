using System;
using Inventory.Domain.Enums;

namespace Inventory.Domain.Entities
{
    public class InventoryTransaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StoreId { get; set; }
        
        // Cross-service reference to Product.ProductVariants (no physical FK)
        public Guid ProductVariantId { get; set; }
        
        public InventoryTransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        
        // ReferenceType: ORDER, SUPPLY_REQUEST, MANUAL
        public string? ReferenceType { get; set; }
        public Guid? ReferenceId { get; set; }
        public string? Note { get; set; }
        
        // Cross-service reference to IAM.Users (no physical FK)
        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Store Store { get; set; } = null!;
    }
}
