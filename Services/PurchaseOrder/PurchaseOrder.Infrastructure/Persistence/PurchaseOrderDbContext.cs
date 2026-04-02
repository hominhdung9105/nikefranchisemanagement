using PurchaseOrder.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace PurchaseOrder.Infrastructure.Persistence
{
    public class PurchaseOrderDbContext : DbContext
    {
        public PurchaseOrderDbContext(DbContextOptions<PurchaseOrderDbContext> options)
            : base(options) { }

        public DbSet<PurchaseOrder.Domain.Entities.PurchaseOrder> PurchaseOrders => Set<PurchaseOrder.Domain.Entities.PurchaseOrder>();
        public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PurchaseOrderDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
