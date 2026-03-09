using Payment.Domain.Enums;

namespace Payment.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Cross-service reference to Order.Orders (no physical FK)
        public Guid OrderId { get; set; }

        public string OrderCode { get; set; } = string.Empty;

        // Cross-service reference to Inventory.Stores (no physical FK)
        public Guid StoreId { get; set; }

        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Paid;
        public string? TransactionCode { get; set; }

        // Cross-service reference to IAM.Users - Staff (no physical FK)
        public Guid CreatedBy { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
