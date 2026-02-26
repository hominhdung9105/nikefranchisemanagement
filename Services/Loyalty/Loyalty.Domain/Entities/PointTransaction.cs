using System;
using Loyalty.Domain.Enums;

namespace Loyalty.Domain.Entities
{
    public class PointTransaction
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid AccountId { get; set; }
        
        // Cross-service reference to Order.Orders (no physical FK)
        public Guid? OrderId { get; set; }
        
        public PointTransactionType Type { get; set; }
        public int Points { get; set; }
        public int BalanceAfter { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public LoyaltyAccount Account { get; set; } = null!;
    }
}
