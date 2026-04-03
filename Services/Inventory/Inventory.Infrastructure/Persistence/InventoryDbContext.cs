using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;

namespace Inventory.Infrastructure.Persistence
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options) { }

        public DbSet<Store> Stores => Set<Store>();
        public DbSet<InspectorProfile> InspectorProfiles => Set<InspectorProfile>();
        public DbSet<StoreInventory> Inventories => Set<StoreInventory>();
        public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
        public DbSet<StoreStatusHistory> StoreStatusHistories => Set<StoreStatusHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);
            modelBuilder.Ignore<InspectorProfile>();
            base.OnModelCreating(modelBuilder);
        }
    }
}

