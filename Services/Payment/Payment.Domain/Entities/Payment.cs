using System;
using System.Collections.Generic;
using Payment.Domain.Enums;

namespace Payment.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        // Cross-service reference to Order.Orders (no physical FK)
        public Guid OrderId { get; set; }
        
        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionCode { get; set; }
        public PaymentTransactionStatus Status { get; set; }
        public string? GatewayResponse { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Refund> Refunds { get; set; } = new List<Refund>();
    }
}
