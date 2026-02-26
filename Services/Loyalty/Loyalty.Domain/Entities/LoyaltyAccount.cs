using System;
using System.Collections.Generic;

namespace Loyalty.Domain.Entities
{
    public class LoyaltyAccount
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        // Cross-service reference to UserProfile.CustomerProfiles (no physical FK)
        public Guid CustomerId { get; set; }
        
        public Guid TierId { get; set; }
        public int CurrentPoints { get; set; } = 0;
        public int TotalEarnedPoints { get; set; } = 0;
        public decimal TotalSpent { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public LoyaltyTier Tier { get; set; } = null!;
        public ICollection<PointTransaction> PointTransactions { get; set; } = new List<PointTransaction>();
    }
}
