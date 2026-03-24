using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder with 5 stores and ~500 inventory records (100 products × 5 stores)
    /// </summary>
    public class DataSeeder
    {
        private readonly InventoryDbContext _context;

        // Fixed GUIDs for test franchisees (cross-service references)
        private static readonly Guid TestFranchiseeId = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid TestFranchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");

        // Fixed GUIDs for test stores
        private static readonly Guid Store1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid Store2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");
        private static readonly Guid Store3Id = Guid.Parse("30000000-0000-0000-0000-000000000003");
        private static readonly Guid Store4Id = Guid.Parse("30000000-0000-0000-0000-000000000004");
        private static readonly Guid Store5Id = Guid.Parse("30000000-0000-0000-0000-000000000005");

        public DataSeeder(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Seed stores - only add if they don't exist by ID
            var stores = GetPreconfiguredStores().ToList();
            var existingStoreIds = await _context.Stores
                .Select(s => s.Id)
                .ToListAsync();

            foreach (var store in stores)
            {
                if (!existingStoreIds.Contains(store.Id))
                {
                    await _context.Stores.AddAsync(store);
                }
            }
            await _context.SaveChangesAsync();

            // Seed inventory only if it doesn't already exist
            var inventoryCount = await _context.Inventories.CountAsync();
            if (inventoryCount == 0)
            {
                var inventories = GetPreconfiguredInventories();
                await _context.Inventories.AddRangeAsync(inventories);
                await _context.SaveChangesAsync();
            }
        }

        private static IEnumerable<Store> GetPreconfiguredStores()
        {
            // Cross-service references to Franchise.FranchiseContracts
            var Contract1Id = Guid.Parse("60000000-0000-0000-0000-000000000001");
            var Contract2Id = Guid.Parse("60000000-0000-0000-0000-000000000002");
            var Contract3Id = Guid.Parse("60000000-0000-0000-0000-000000000003");
            var Contract4Id = Guid.Parse("60000000-0000-0000-0000-000000000004");
            var Contract5Id = Guid.Parse("60000000-0000-0000-0000-000000000005");
            // Admin who created the stores
            var TestAdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            return new List<Store>
            {
                new Store
                {
                    Id = Store1Id,
                    FranchiseeId = TestFranchiseeId,
                    ContractId = Contract1Id,
                    Name = "Nike Store Ho Chi Minh - District 1",
                    AddressLine = "123 Nguyen Hue, Ben Nghe Ward",
                    City = "Ho Chi Minh City",
                    Region = "South",
                    Area = 150m,
                    Phone = "+84-28-1234-5678",
                    Email = "hcm.d1@nike.vn",
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = TestAdminUserId,
                    StatusUpdatedAt = DateTime.UtcNow.AddDays(-25),
                    CreatedAt = DateTime.UtcNow.AddDays(-28)
                },
                new Store
                {
                    Id = Store2Id,
                    FranchiseeId = TestFranchiseeId,
                    ContractId = Contract3Id,
                    Name = "Nike Store Hanoi - Hoan Kiem",
                    AddressLine = "456 Ba Trieu, Hoan Kiem District",
                    City = "Hanoi",
                    Region = "North",
                    Area = 120m,
                    Phone = "+84-24-9876-5432",
                    Email = "hanoi.hk@nike.vn",
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = TestAdminUserId,
                    StatusUpdatedAt = DateTime.UtcNow.AddDays(-20),
                    CreatedAt = DateTime.UtcNow.AddDays(-25)
                },
                new Store
                {
                    Id = Store3Id,
                    FranchiseeId = TestFranchisee2Id,
                    ContractId = Contract2Id,
                    Name = "Nike Store Da Nang - Hai Chau",
                    AddressLine = "789 Tran Phu, Hai Chau District",
                    City = "Da Nang",
                    Region = "Central",
                    Area = 100m,
                    Phone = "+84-236-3456-789",
                    Email = "danang.hc@nike.vn",
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = TestAdminUserId,
                    StatusUpdatedAt = DateTime.UtcNow.AddDays(-15),
                    CreatedAt = DateTime.UtcNow.AddDays(-18)
                },
                new Store
                {
                    Id = Store4Id,
                    FranchiseeId = TestFranchiseeId,
                    ContractId = Contract4Id,
                    Name = "Nike Store Ho Chi Minh - Phu My Hung",
                    AddressLine = "Crescent Mall, Nguyen Van Linh Parkway",
                    City = "Ho Chi Minh City",
                    Region = "South",
                    Area = 200m,
                    Phone = "+84-28-5555-6666",
                    Email = "hcm.pmh@nike.vn",
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = TestAdminUserId,
                    StatusUpdatedAt = DateTime.UtcNow.AddDays(-12),
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                },
                new Store
                {
                    Id = Store5Id,
                    FranchiseeId = TestFranchisee2Id,
                    ContractId = Contract5Id,
                    Name = "Nike Store Can Tho - Ninh Kieu",
                    AddressLine = "111 Tran Hung Dao, Ninh Kieu District",
                    City = "Can Tho",
                    Region = "South",
                    Area = 80m,
                    Phone = "+84-292-7777-8888",
                    Email = "cantho.nk@nike.vn",
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = TestAdminUserId,
                    StatusUpdatedAt = DateTime.UtcNow.AddDays(-10),
                    CreatedAt = DateTime.UtcNow.AddDays(-12)
                }
            };
        }

        private static IEnumerable<StoreInventory> GetPreconfiguredInventories()
        {
            var inventories = new List<StoreInventory>();
            var random = new Random(42); // Fixed seed for reproducible data

            // Generate inventory for 100 products
            // Product IDs: 20000001 to 20000100
            // Each product has multiple variants, but we'll create inventory for main variants only
            int variantCounter = 1;

            // For each of 100 products, create 1-2 main variants and assign inventory across stores
            for (int productId = 1; productId <= 100; productId++)
            {
                // Each product gets 1-2 main color variants
                int colorVariants = (productId % 3 == 0) ? 2 : 1;

                for (int colorIdx = 0; colorIdx < colorVariants; colorIdx++)
                {
                    // Generate variant ID matching Product service format
                    var variantId = Guid.Parse($"21{variantCounter:D6}-0000-0000-0000-000000000000");
                    variantCounter++;

                    // Create inventory for this variant in all 5 stores
                    foreach (var storeId in new[] { Store1Id, Store2Id, Store3Id, Store4Id, Store5Id })
                    {
                        inventories.Add(new StoreInventory
                        {
                            Id = Guid.NewGuid(),
                            StoreId = storeId,
                            ProductVariantId = variantId,
                            Quantity = GenerateRealisticQuantity(random, storeId, productId),
                                                        LowStockThreshold = 10,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }
                }
            }

            return inventories;
        }

        private static int GenerateRealisticQuantity(Random random, Guid storeId, int productId)
        {
            // Base quantity varies by product type (based on productId)
            int baseMin, baseMax;

            // Products 1-40: Men's Shoes (higher stock)
            if (productId <= 40)
            {
                baseMin = 30;
                baseMax = 100;
            }
            // Products 41-70: Women's Shoes (good stock)
            else if (productId <= 70)
            {
                baseMin = 25;
                baseMax = 80;
            }
            // Products 71-85: Kids Shoes (moderate stock)
            else if (productId <= 85)
            {
                baseMin = 20;
                baseMax = 60;
            }
            // Products 86-95: Clothing (lower stock)
            else if (productId <= 95)
            {
                baseMin = 15;
                baseMax = 50;
            }
            // Products 96-100: Accessories (lowest stock)
            else
            {
                baseMin = 10;
                baseMax = 40;
            }

            // Adjust by store location
            double storeMultiplier;

            // HCM District 1 (flagship store) - 100% of base
            if (storeId == Store1Id)
                storeMultiplier = 1.0;
            // HCM Phu My Hung (mall store) - 90% of base
            else if (storeId == Store4Id)
                storeMultiplier = 0.9;
            // Hanoi Hoan Kiem - 85% of base
            else if (storeId == Store2Id)
                storeMultiplier = 0.85;
            // Da Nang - 70% of base
            else if (storeId == Store3Id)
                storeMultiplier = 0.7;
            // Can Tho - 60% of base
            else
                storeMultiplier = 0.6;

            int adjustedMin = (int)(baseMin * storeMultiplier);
            int adjustedMax = (int)(baseMax * storeMultiplier);

            return random.Next(adjustedMin, adjustedMax + 1);
        }
    }
}
