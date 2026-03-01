using Microsoft.EntityFrameworkCore;
using Inventory.Domain.Entities;

namespace Inventory.Infrastructure.Persistence
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options) { }

        public DbSet<Store> Stores => Set<Store>();
        public DbSet<StoreInventory> Inventories => Set<StoreInventory>();
        public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

        // CORE FLOW 1: New tables for stock reservation and idempotency
        public DbSet<StockReservation> StockReservations => Set<StockReservation>();
        public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
