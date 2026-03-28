using PurchaseOrder.Domain.Enums;

namespace PurchaseOrder.Domain.Entities
{
    public class PurchaseOrder
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Code { get; set; } = string.Empty;

        // Cross-service reference to Franchise.Franchisees (no physical FK)
        public Guid FranchiseeId { get; set; }

        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }

        public PurchaseOrderStatus Status { get; set; } = PurchaseOrderStatus.Draft;
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }

        // Cross-service reference to IAM.Users - Admin HQ (no physical FK)
        public Guid? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public string? RejectReason { get; set; }
        public string? CancelReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    }
}
