using Microsoft.EntityFrameworkCore;
using Policy.Domain.Entities;
using Policy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Policy.Infrastructure.Persistence
{
    public class PolicyDbContextSeed
    {
        private readonly PolicyDbContext _context;

        // Fixed GUIDs for test policies
        private static readonly Guid WarrantyPolicyId = Guid.Parse("50000000-0000-0000-0000-000000000001");
        private static readonly Guid ReturnPolicyId = Guid.Parse("50000000-0000-0000-0000-000000000002");
        private static readonly Guid DiscountPolicyId = Guid.Parse("50000000-0000-0000-0000-000000000003");
        private static readonly Guid LoyaltyPolicyId = Guid.Parse("50000000-0000-0000-0000-000000000004");

        public PolicyDbContextSeed(PolicyDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed policies only if they don't already exist
            if (!await _context.Policies.AnyAsync())
            {
                var policies = GetPreconfiguredPolicies();
                await _context.Policies.AddRangeAsync(policies);
                await _context.SaveChangesAsync();
            }
        }

        private static IEnumerable<Policy.Domain.Entities.Policy> GetPreconfiguredPolicies()
        {
            return new List<Policy.Domain.Entities.Policy>
            {
                // Warranty Policy
                new Policy.Domain.Entities.Policy
                {
                    Id = WarrantyPolicyId,
                    Type = PolicyType.Warranty,
                    Name = "Nike Standard Warranty Policy",
                    Content = "Nike products come with a standard manufacturer's warranty covering defects in materials and workmanship.",
                    Version = 1,
                    EffectiveDate = new DateTime(2024, 1, 1),
                    ExpiryDate = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    Rules = new List<PolicyRule>
                    {
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = WarrantyPolicyId,
                            RuleKey = "WARRANTY_PERIOD_DAYS",
                            RuleValue = "365",
                            CreatedAt = DateTime.UtcNow
                        },
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = WarrantyPolicyId,
                            RuleKey = "COVERS_MANUFACTURING_DEFECTS",
                            RuleValue = "true",
                            CreatedAt = DateTime.UtcNow
                        }
                    }
                },

                // Return Policy
                new Policy.Domain.Entities.Policy
                {
                    Id = ReturnPolicyId,
                    Type = PolicyType.Return,
                    Name = "Nike 30-Day Return Policy",
                    Content = "You can return your Nike purchase within 30 days of receipt for any reason.",
                    Version = 1,
                    EffectiveDate = new DateTime(2024, 1, 1),
                    ExpiryDate = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    Rules = new List<PolicyRule>
                    {
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = ReturnPolicyId,
                            RuleKey = "MAX_RETURN_DAYS",
                            RuleValue = "30",
                            CreatedAt = DateTime.UtcNow
                        },
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = ReturnPolicyId,
                            RuleKey = "REQUIRES_ORIGINAL_PACKAGING",
                            RuleValue = "false",
                            CreatedAt = DateTime.UtcNow
                        },
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = ReturnPolicyId,
                            RuleKey = "REFUND_METHOD",
                            RuleValue = "ORIGINAL_PAYMENT_METHOD",
                            CreatedAt = DateTime.UtcNow
                        }
                    }
                },

                // Discount Policy
                new Policy.Domain.Entities.Policy
                {
                    Id = DiscountPolicyId,
                    Type = PolicyType.Discount,
                    Name = "Student Discount Program",
                    Content = "Verified students receive a 10% discount on all regular-priced items.",
                    Version = 1,
                    EffectiveDate = new DateTime(2024, 1, 1),
                    ExpiryDate = new DateTime(2024, 12, 31),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    Rules = new List<PolicyRule>
                    {
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = DiscountPolicyId,
                            RuleKey = "DISCOUNT_PERCENTAGE",
                            RuleValue = "10",
                            CreatedAt = DateTime.UtcNow
                        },
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = DiscountPolicyId,
                            RuleKey = "REQUIRES_VERIFICATION",
                            RuleValue = "true",
                            CreatedAt = DateTime.UtcNow
                        }
                    }
                },

                // Loyalty Policy
                new Policy.Domain.Entities.Policy
                {
                    Id = LoyaltyPolicyId,
                    Type = PolicyType.Loyalty,
                    Name = "Nike Membership Rewards",
                    Content = "Earn points on every purchase and unlock exclusive benefits as you progress through membership tiers.",
                    Version = 1,
                    EffectiveDate = new DateTime(2024, 1, 1),
                    ExpiryDate = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    Rules = new List<PolicyRule>
                    {
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = LoyaltyPolicyId,
                            RuleKey = "POINTS_PER_DOLLAR",
                            RuleValue = "1",
                            CreatedAt = DateTime.UtcNow
                        },
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = LoyaltyPolicyId,
                            RuleKey = "POINTS_EXPIRY_DAYS",
                            RuleValue = "365",
                            CreatedAt = DateTime.UtcNow
                        },
                        new PolicyRule
                        {
                            Id = Guid.NewGuid(),
                            PolicyId = LoyaltyPolicyId,
                            RuleKey = "MIN_POINTS_FOR_REDEMPTION",
                            RuleValue = "100",
                            CreatedAt = DateTime.UtcNow
                        }
                    }
                }
            };
        }
    }
}
