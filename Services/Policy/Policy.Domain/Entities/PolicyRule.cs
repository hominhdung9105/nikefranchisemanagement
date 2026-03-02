using System;

namespace Policy.Domain.Entities
{
    public class PolicyRule
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid PolicyId { get; set; }
        public string RuleKey { get; set; } = string.Empty;
        public string RuleValue { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Policy Policy { get; set; } = null!;
    }
}
