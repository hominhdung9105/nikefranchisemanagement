using Microsoft.EntityFrameworkCore;
using Policy.Domain.Entities;
using Policy.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Policy.Infrastructure.Persistence
{
    public static class PolicyDbContextSeed
    {
        public static async Task SeedAsync(PolicyDbContext context)
        {
            if (!context.Policies.Any())
            {
                var policies = new List<Policy.Domain.Entities.Policy>
                {
                    // Warranty Policy
                    new Policy.Domain.Entities.Policy
                    {
                        Id = Guid.NewGuid(),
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
                                RuleKey = "WARRANTY_PERIOD_DAYS",
                                RuleValue = "365",
                                CreatedAt = DateTime.UtcNow
                            },
                            new PolicyRule
                            {
                                Id = Guid.NewGuid(),
                                RuleKey = "COVERS_MANUFACTURING_DEFECTS",
                                RuleValue = "true",
                                CreatedAt = DateTime.UtcNow
                            }
                        }
                    },

                    // Return Policy
                    new Policy.Domain.Entities.Policy
                    {
                        Id = Guid.NewGuid(),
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
                                RuleKey = "MAX_RETURN_DAYS",
                                RuleValue = "30",
                                CreatedAt = DateTime.UtcNow
                            },
                            new PolicyRule
                            {
                                Id = Guid.NewGuid(),
                                RuleKey = "REQUIRES_ORIGINAL_PACKAGING",
                                RuleValue = "false",
                                CreatedAt = DateTime.UtcNow
                            },
                            new PolicyRule
                            {
                                Id = Guid.NewGuid(),
                                RuleKey = "REFUND_METHOD",
                                RuleValue = "ORIGINAL_PAYMENT_METHOD",
                                CreatedAt = DateTime.UtcNow
                            }
                        }
                    },

                    // Discount Policy
                    new Policy.Domain.Entities.Policy
                    {
                        Id = Guid.NewGuid(),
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
                                RuleKey = "DISCOUNT_PERCENTAGE",
                                RuleValue = "10",
                                CreatedAt = DateTime.UtcNow
                            },
                            new PolicyRule
                            {
                                Id = Guid.NewGuid(),
                                RuleKey = "REQUIRES_VERIFICATION",
                                RuleValue = "true",
                                CreatedAt = DateTime.UtcNow
                            }
                        }
                    },

                    // Loyalty Policy
                    new Policy.Domain.Entities.Policy
                    {
                        Id = Guid.NewGuid(),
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
                                RuleKey = "POINTS_PER_DOLLAR",
                                RuleValue = "1",
                                CreatedAt = DateTime.UtcNow
                            },
                            new PolicyRule
                            {
                                Id = Guid.NewGuid(),
                                RuleKey = "POINTS_EXPIRY_DAYS",
                                RuleValue = "365",
                                CreatedAt = DateTime.UtcNow
                            },
                            new PolicyRule
                            {
                                Id = Guid.NewGuid(),
                                RuleKey = "MIN_POINTS_FOR_REDEMPTION",
                                RuleValue = "100",
                                CreatedAt = DateTime.UtcNow
                            }
                        }
                    }
                };

                await context.Policies.AddRangeAsync(policies);
                await context.SaveChangesAsync();
            }
        }
    }
}
