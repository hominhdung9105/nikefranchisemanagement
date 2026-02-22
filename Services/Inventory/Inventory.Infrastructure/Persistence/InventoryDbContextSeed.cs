using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Inventory.Infrastructure.Persistence
{
    public static class InventoryDbContextSeed
    {
        public static async Task SeedAsync(InventoryDbContext context)
        {
            if (!context.Stores.Any())
            {
                var stores = new List<Store>
                {
                    new Store
                    {
                        Id = Guid.NewGuid(),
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
                        Id = Guid.NewGuid(),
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
                        Id = Guid.NewGuid(),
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
                        Id = Guid.NewGuid(),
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
                        Id = Guid.NewGuid(),
                        Name = "Nike Store Can Tho - Ninh Kieu",
                        AddressLine = "111 Tran Hung Dao, Ninh Kieu District",
                        City = "Can Tho",
                        Phone = "+84-292-7777-8888",
                        Email = "cantho.nk@nike.vn",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Stores.AddRangeAsync(stores);
                await context.SaveChangesAsync();
            }
        }
    }
}
