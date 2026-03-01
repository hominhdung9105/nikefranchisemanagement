using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inventory.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder with 5 stores and ~3500 inventory records (700 variants × 5 stores)
    /// </summary>
    public class DataSeeder
    {
        private readonly InventoryDbContext _context;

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
            // Seed stores only if they don't already exist
            if (!await _context.Stores.AnyAsync())
            {
                var stores = GetPreconfiguredStores();
                await _context.Stores.AddRangeAsync(stores);
                await _context.SaveChangesAsync();
            }

            // Seed inventory only if it doesn't already exist
            if (!await _context.Inventories.AnyAsync())
            {
                var inventories = InventoryDataGenerator.GenerateInventories();
                await _context.Inventories.AddRangeAsync(inventories);
                await _context.SaveChangesAsync();
            }
        }

        private static IEnumerable<Store> GetPreconfiguredStores()
        {
            return new List<Store>
            {
                new Store
                {
                    Id = Store1Id,
                    Name = "Nike Store Ho Chi Minh - District 1",
                    AddressLine = "123 Nguyen Hue, Ben Nghe Ward",
                    City = "Ho Chi Minh City",
                    Phone = "+84-28-1234-5678",
                    Email = "hcm.d1@nike.vn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Store
                {
                    Id = Store2Id,
                    Name = "Nike Store Hanoi - Hoan Kiem",
                    AddressLine = "456 Ba Trieu, Hoan Kiem District",
                    City = "Hanoi",
                    Phone = "+84-24-9876-5432",
                    Email = "hanoi.hk@nike.vn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Store
                {
                    Id = Store3Id,
                    Name = "Nike Store Da Nang - Hai Chau",
                    AddressLine = "789 Tran Phu, Hai Chau District",
                    City = "Da Nang",
                    Phone = "+84-236-3456-789",
                    Email = "danang.hc@nike.vn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Store
                {
                    Id = Store4Id,
                    Name = "Nike Store Ho Chi Minh - Phu My Hung",
                    AddressLine = "Crescent Mall, Nguyen Van Linh Parkway",
                    City = "Ho Chi Minh City",
                    Phone = "+84-28-5555-6666",
                    Email = "hcm.pmh@nike.vn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Store
                {
                    Id = Store5Id,
                    Name = "Nike Store Can Tho - Ninh Kieu",
                    AddressLine = "111 Tran Hung Dao, Ninh Kieu District",
                    City = "Can Tho",
                    Phone = "+84-292-7777-8888",
                    Email = "cantho.nk@nike.vn",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
        }
    }
}
