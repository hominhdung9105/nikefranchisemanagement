using System;
using System.Collections.Generic;
using Policy.Domain.Enums;

namespace Policy.Domain.Entities
{
    public class Policy
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public PolicyType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public int Version { get; set; } = 1;
        public DateTime EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<PolicyRule> Rules { get; set; } = new List<PolicyRule>();
    }
}
