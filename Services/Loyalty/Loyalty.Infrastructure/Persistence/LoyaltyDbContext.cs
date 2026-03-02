using Microsoft.EntityFrameworkCore;
using Loyalty.Domain.Entities;

namespace Loyalty.Infrastructure.Persistence
{
    public class LoyaltyDbContext : DbContext
    {
        public LoyaltyDbContext(DbContextOptions<LoyaltyDbContext> options)
            : base(options) { }

        public DbSet<LoyaltyTier> LoyaltyTiers => Set<LoyaltyTier>();
        public DbSet<LoyaltyAccount> LoyaltyAccounts => Set<LoyaltyAccount>();
        public DbSet<PointTransaction> PointTransactions => Set<PointTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoyaltyDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
