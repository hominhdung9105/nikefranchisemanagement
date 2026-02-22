using Microsoft.EntityFrameworkCore;
using Loyalty.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Loyalty.Infrastructure.Persistence
{
    public static class LoyaltyDbContextSeed
    {
        public static async Task SeedAsync(LoyaltyDbContext context)
        {
            if (!context.LoyaltyTiers.Any())
            {
                var tiers = new List<LoyaltyTier>
                {
                    new LoyaltyTier
                    {
                        Id = Guid.NewGuid(),
                        Name = "Bronze",
                        MinSpending = 0,
                        PointMultiplier = 1.0m,
                        Benefits = @"{
                            ""welcomeGift"": ""10% discount on first purchase"",
                            ""birthdayReward"": ""100 bonus points"",
                            ""exclusiveAccess"": false
                        }",
                        IsActive = true,
                        SortOrder = 1
                    },
                    new LoyaltyTier
                    {
                        Id = Guid.NewGuid(),
                        Name = "Silver",
                        MinSpending = 5000000, // 5 million VND
                        PointMultiplier = 1.25m,
                        Benefits = @"{
                            ""earlyAccess"": ""New product launches"",
                            ""birthdayReward"": ""200 bonus points"",
                            ""freeShipping"": ""For orders above 1,000,000 VND"",
                            ""exclusiveAccess"": false
                        }",
                        IsActive = true,
                        SortOrder = 2
                    },
                    new LoyaltyTier
                    {
                        Id = Guid.NewGuid(),
                        Name = "Gold",
                        MinSpending = 15000000, // 15 million VND
                        PointMultiplier = 1.5m,
                        Benefits = @"{
                            ""earlyAccess"": ""New product launches + exclusive collections"",
                            ""birthdayReward"": ""500 bonus points"",
                            ""freeShipping"": ""All orders"",
                            ""personalShopper"": true,
                            ""exclusiveAccess"": true
                        }",
                        IsActive = true,
                        SortOrder = 3
                    },
                    new LoyaltyTier
                    {
                        Id = Guid.NewGuid(),
                        Name = "Platinum",
                        MinSpending = 50000000, // 50 million VND
                        PointMultiplier = 2.0m,
                        Benefits = @"{
                            ""vipAccess"": ""Private shopping events"",
                            ""birthdayReward"": ""1000 bonus points + special gift"",
                            ""freeShipping"": ""All orders + priority delivery"",
                            ""personalShopper"": true,
                            ""conciergeService"": true,
                            ""exclusiveCollections"": ""First access to limited editions"",
                            ""annualGift"": ""Premium Nike merchandise""
                        }",
                        IsActive = true,
                        SortOrder = 4
                    }
                };

                await context.LoyaltyTiers.AddRangeAsync(tiers);
                await context.SaveChangesAsync();
            }
        }
    }
}
