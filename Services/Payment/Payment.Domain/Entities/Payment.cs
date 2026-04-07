using Payment.Domain.Enums;

namespace Payment.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Target type to distinguish between standard Orders and PurchaseOrders
        public string TargetType { get; set; } = "Order"; // Default to backward compatibility

        // Cross-service reference to Order.Orders (no physical FK)
        public Guid OrderId { get; set; }

        public string OrderCode { get; set; } = string.Empty;

        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }

        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? TransactionCode { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
