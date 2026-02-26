using System;
using System.Collections.Generic;

namespace Loyalty.Domain.Entities
{
    public class LoyaltyTier
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public decimal MinSpending { get; set; }
        public decimal PointMultiplier { get; set; } = 1.0m;
        public string? Benefits { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; } = 0;

        // Navigation property
        public ICollection<LoyaltyAccount> LoyaltyAccounts { get; set; } = new List<LoyaltyAccount>();
    }
}
