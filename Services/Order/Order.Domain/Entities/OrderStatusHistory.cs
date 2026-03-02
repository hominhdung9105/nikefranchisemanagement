using System;
using Order.Domain.Enums;

namespace Order.Domain.Entities
{
    public class OrderStatusHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrderId { get; set; }
        public OrderStatus FromStatus { get; set; }
        public OrderStatus ToStatus { get; set; }
        public string? Note { get; set; }
        
        // Cross-service reference to IAM.Users (no physical FK)
        public Guid ChangedBy { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Order Order { get; set; } = null!;
    }
}
