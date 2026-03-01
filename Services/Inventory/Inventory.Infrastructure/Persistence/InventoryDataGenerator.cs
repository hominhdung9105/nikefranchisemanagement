using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Inventory.Infrastructure.Persistence
{
    /// <summary>
    /// Generates inventory data for all product variants across all stores
    /// Matches with ProductDataGenerator variant IDs
    /// </summary>
    public static class InventoryDataGenerator
    {
        private static readonly Guid[] StoreIds = new[]
        {
            Guid.Parse("30000000-0000-0000-0000-000000000001"), // HCM District 1
            Guid.Parse("30000000-0000-0000-0000-000000000002"), // Hanoi Hoan Kiem
            Guid.Parse("30000000-0000-0000-0000-000000000003"), // Da Nang Hai Chau
            Guid.Parse("30000000-0000-0000-0000-000000000004"), // HCM Phu My Hung
            Guid.Parse("30000000-0000-0000-0000-000000000005")  // Can Tho Ninh Kieu
        };

        public static IEnumerable<StoreInventory> GenerateInventories()
        {
            var inventories = new List<StoreInventory>();
            var random = new Random(42); // Fixed seed for reproducible data

            // Generate all variant IDs (matching ProductDataGenerator)
            var allVariantIds = GenerateAllVariantIds();

            // Create inventory for each store and variant combination
            foreach (var storeId in StoreIds)
            {
                foreach (var variantId in allVariantIds)
                {
                    var inventory = new StoreInventory
                    {
                        Id = Guid.NewGuid(),
                        StoreId = storeId,
                        ProductVariantId = variantId,
                        Quantity = GenerateRealisticQuantity(random, storeId),
                        ReservedQuantity = 0,
                        LowStockThreshold = 10,
                        UpdatedAt = DateTime.UtcNow
                    };

                    inventories.Add(inventory);
                }
            }

            return inventories;
        }

        private static int GenerateRealisticQuantity(Random random, Guid storeId)
        {
            // HCM District 1 (flagship store) - higher stock
            if (storeId == StoreIds[0])
                return random.Next(50, 150);

            // HCM Phu My Hung (mall store) - good stock
            if (storeId == StoreIds[3])
                return random.Next(40, 120);

            // Hanoi Hoan Kiem - good stock
            if (storeId == StoreIds[1])
                return random.Next(30, 100);

            // Da Nang - moderate stock
            if (storeId == StoreIds[2])
                return random.Next(20, 80);

            // Can Tho - lower stock
            return random.Next(10, 60);
        }

        /// <summary>
        /// Generate all variant IDs matching ProductDataGenerator
        /// Format: 21XXXXXX-0000-0000-0000-000000000000
        /// </summary>
        private static IEnumerable<Guid> GenerateAllVariantIds()
        {
            var variantIds = new List<Guid>();

            // Based on ProductDataGenerator logic:
            // - ~105 products
            // - Each product has multiple variants (colors × sizes)
            // - Average ~5-10 variants per product
            // - Total ~500-700 variants

            // For simplicity, we'll generate variant IDs sequentially
            // This matches the ProductDataGenerator counter logic
            for (int i = 1; i <= 700; i++)
            {
                var variantId = Guid.Parse($"21{i:D6}-0000-0000-0000-000000000000");
                variantIds.Add(variantId);
            }

            return variantIds;
        }
    }
}
