using Microsoft.EntityFrameworkCore;
using SupplyRequest.Domain.Entities;

namespace SupplyRequest.Infrastructure.Persistence
{
    public class SupplyRequestDbContext : DbContext
    {
        public SupplyRequestDbContext(DbContextOptions<SupplyRequestDbContext> options)
            : base(options) { }

        public DbSet<SupplyRequest.Domain.Entities.SupplyRequest> SupplyRequests => Set<SupplyRequest.Domain.Entities.SupplyRequest>();
        public DbSet<SupplyRequestItem> SupplyRequestItems => Set<SupplyRequestItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SupplyRequestDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
