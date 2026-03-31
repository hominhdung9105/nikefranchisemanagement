using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Persistence
{
    /// <summary>
    /// Seeds two operational stores and a compact inventory set for demo accounts.
    /// Admin and Consultant use the first store as their shared operational reference.
    /// </summary>
    public class DataSeeder
    {
        private readonly InventoryDbContext _context;

        private static readonly Guid Franchisee1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid Franchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");

        private static readonly Guid Store1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid Store2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");

        private static readonly Guid Contract1Id = Guid.Parse("60000000-0000-0000-0000-000000000001");
        private static readonly Guid Contract2Id = Guid.Parse("60000000-0000-0000-0000-000000000002");

        private static readonly Guid AdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        private static readonly Guid ManagerUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        private static readonly Guid SouthInspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000009");
        private static readonly Guid NorthInspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000012");
        private static readonly Guid CentralInspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000013");

        private static readonly Guid[] LegacyStoreIds = Enumerable.Range(1, 5)
            .Select(i => Guid.Parse($"30000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly Guid[] SeedInspectorUserIds =
        {
            NorthInspectorUserId,
            SouthInspectorUserId,
            CentralInspectorUserId
        };

        private static readonly (Guid VariantId, int Store1Qty, int Store2Qty, int LowStockThreshold)[] InventoryCatalog =
        {
            (Guid.Parse("21000001-0000-0000-0000-000000000000"), 42, 28, 10),
            (Guid.Parse("21000002-0000-0000-0000-000000000000"), 36, 24, 10),
            (Guid.Parse("21000011-0000-0000-0000-000000000000"), 25, 18, 8),
            (Guid.Parse("21000012-0000-0000-0000-000000000000"), 30, 20, 8),
            (Guid.Parse("21000021-0000-0000-0000-000000000000"), 18, 14, 6),
            (Guid.Parse("21000031-0000-0000-0000-000000000000"), 22, 16, 8),
            (Guid.Parse("21000046-0000-0000-0000-000000000000"), 16, 12, 5),
            (Guid.Parse("21000056-0000-0000-0000-000000000000"), 12, 9, 5)
        };

        public DataSeeder(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await EnsureInspectorProfilesAsync();

            if (!await HasExistingDataAsync())
            {
                await SeedStoresAsync();
                await SeedInventoriesAsync();
            }

            await AssignUnassignedStoresAsync();
        }

        private async Task<bool> HasExistingDataAsync()
        {
            return await _context.Stores.AnyAsync()
                || await _context.Inventories.AnyAsync()
                || await _context.InventoryTransactions.AnyAsync()
                || await _context.StoreStatusHistories.AnyAsync();
        }

        private async Task EnsureInspectorProfilesAsync()
        {
            var profiles = new[]
            {
                new { UserId = NorthInspectorUserId, Region = "North", Capacity = 6 },
                new { UserId = SouthInspectorUserId, Region = "South", Capacity = 6 },
                new { UserId = CentralInspectorUserId, Region = "Central", Capacity = 6 }
            };

            foreach (var profile in profiles)
            {
                var existing = await _context.InspectorProfiles.FindAsync(profile.UserId);
                if (existing == null)
                {
                    await _context.InspectorProfiles.AddAsync(new InspectorProfile
                    {
                        UserId = profile.UserId,
                        Region = profile.Region,
                        MaxActiveStores = profile.Capacity,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    });
                    continue;
                }

                existing.Region = profile.Region;
                existing.MaxActiveStores = profile.Capacity;
                existing.IsActive = true;
                existing.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        private async Task CleanupSeedDataAsync()
        {
            var histories = await _context.StoreStatusHistories
                .Where(x => LegacyStoreIds.Contains(x.StoreId))
                .ToListAsync();
            var transactions = await _context.InventoryTransactions
                .Where(x => LegacyStoreIds.Contains(x.StoreId))
                .ToListAsync();
            var inventories = await _context.Inventories
                .Where(x => LegacyStoreIds.Contains(x.StoreId))
                .ToListAsync();
            var stores = await _context.Stores
                .Where(x => LegacyStoreIds.Contains(x.Id))
                .ToListAsync();

            _context.StoreStatusHistories.RemoveRange(histories);
            _context.InventoryTransactions.RemoveRange(transactions);
            _context.Inventories.RemoveRange(inventories);
            _context.Stores.RemoveRange(stores);

            await _context.SaveChangesAsync();
        }

        private async Task SeedStoresAsync()
        {
            var now = DateTime.UtcNow;

            await _context.Stores.AddRangeAsync(
                new Store
                {
                    Id = Store1Id,
                    FranchiseeId = Franchisee1Id,
                    ContractId = Contract1Id,
                    Name = "Nike Store Ho Chi Minh - Phu My Hung",
                    AddressLine = "Crescent Mall, Nguyen Van Linh Parkway",
                    City = "Ho Chi Minh City",
                    Region = "South",
                    Area = 220m,
                    Phone = "+84-28-5555-6666",
                    Email = "pmh@nike.local",
                    ManagerUserId = ManagerUserId,
                    AssignedInspectorId = SouthInspectorUserId,
                    AssignedInspectorAt = now.AddMonths(-6).AddDays(-1),
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = AdminUserId,
                    StatusUpdatedAt = now.AddMonths(-6),
                    CreatedAt = now.AddMonths(-6).AddDays(-2)
                },
                new Store
                {
                    Id = Store2Id,
                    FranchiseeId = Franchisee2Id,
                    ContractId = Contract2Id,
                    Name = "Nike Store Hanoi - Hoan Kiem",
                    AddressLine = "456 Ba Trieu, Hoan Kiem District",
                    City = "Hanoi",
                    Region = "North",
                    Area = 140m,
                    Phone = "+84-24-9876-5432",
                    Email = "hoankiem@nike.local",
                    AssignedInspectorId = NorthInspectorUserId,
                    AssignedInspectorAt = now.AddMonths(-5).AddDays(-1),
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = AdminUserId,
                    StatusUpdatedAt = now.AddMonths(-5),
                    CreatedAt = now.AddMonths(-5).AddDays(-2)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedInventoriesAsync()
        {
            var now = DateTime.UtcNow;
            var inventories = new List<StoreInventory>();

            foreach (var item in InventoryCatalog)
            {
                inventories.Add(new StoreInventory
                {
                    Id = Guid.NewGuid(),
                    StoreId = Store1Id,
                    ProductVariantId = item.VariantId,
                    Quantity = item.Store1Qty,
                    LowStockThreshold = item.LowStockThreshold,
                    UpdatedAt = now
                });

                inventories.Add(new StoreInventory
                {
                    Id = Guid.NewGuid(),
                    StoreId = Store2Id,
                    ProductVariantId = item.VariantId,
                    Quantity = item.Store2Qty,
                    LowStockThreshold = item.LowStockThreshold,
                    UpdatedAt = now
                });
            }

            await _context.Inventories.AddRangeAsync(inventories);
            await _context.SaveChangesAsync();
        }

        private async Task AssignUnassignedStoresAsync()
        {
            var activeInspectors = await _context.InspectorProfiles
                .Where(x => x.IsActive && SeedInspectorUserIds.Contains(x.UserId))
                .ToListAsync();

            if (activeInspectors.Count == 0)
            {
                return;
            }

            var stores = await _context.Stores
                .Where(x => !x.AssignedInspectorId.HasValue && !string.IsNullOrWhiteSpace(x.Region))
                .OrderBy(x => x.CreatedAt)
                .ToListAsync();

            if (stores.Count == 0)
            {
                return;
            }

            foreach (var store in stores)
            {
                var candidates = activeInspectors
                    .Where(x => string.Equals(x.Region, store.Region, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (candidates.Count == 0)
                {
                    continue;
                }

                var selected = candidates
                    .Select(candidate => new
                    {
                        candidate.UserId,
                        candidate.MaxActiveStores,
                        ActiveStores = _context.Stores.Count(s =>
                            s.AssignedInspectorId == candidate.UserId
                            && s.Status != StoreStatus.Closed)
                    })
                    .Where(x => x.ActiveStores < x.MaxActiveStores)
                    .OrderBy(x => x.ActiveStores)
                    .ThenBy(x => x.UserId)
                    .FirstOrDefault();

                if (selected == null)
                {
                    continue;
                }

                store.AssignedInspectorId = selected.UserId;
                store.AssignedInspectorAt = DateTime.UtcNow;
                store.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }
    }
}
