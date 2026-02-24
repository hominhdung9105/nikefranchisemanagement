using Microsoft.EntityFrameworkCore;
using Loyalty.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Loyalty.Infrastructure.Persistence
{
    public class LoyaltyDbContextSeed
    {
        private readonly LoyaltyDbContext _context;

        // Fixed GUIDs for test tiers
        private static readonly Guid BronzeTierId = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid SilverTierId = Guid.Parse("40000000-0000-0000-0000-000000000002");
        private static readonly Guid GoldTierId = Guid.Parse("40000000-0000-0000-0000-000000000003");
        private static readonly Guid PlatinumTierId = Guid.Parse("40000000-0000-0000-0000-000000000004");

        public LoyaltyDbContextSeed(LoyaltyDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed loyalty tiers only if they don't already exist
            if (!await _context.LoyaltyTiers.AnyAsync())
            {
                var tiers = GetPreconfiguredTiers();
                await _context.LoyaltyTiers.AddRangeAsync(tiers);
                await _context.SaveChangesAsync();
            }
        }

        private static IEnumerable<LoyaltyTier> GetPreconfiguredTiers()
        {
            return new List<LoyaltyTier>
            {
                new LoyaltyTier
                {
                    Id = BronzeTierId,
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
                    Id = SilverTierId,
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
                    Id = GoldTierId,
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
                    Id = PlatinumTierId,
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
        }
    }
}
