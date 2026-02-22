using System;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities
{
    public class Refund
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PaymentId { get; set; }
        
        // Cross-service reference to Order.ReturnRequests (no physical FK)
        public Guid ReturnRequestId { get; set; }
        
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public RefundStatus Status { get; set; }
        public DateTime? ProcessedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Payment Payment { get; set; } = null!;
    }
}
