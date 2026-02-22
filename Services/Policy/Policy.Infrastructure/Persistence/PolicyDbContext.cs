using Microsoft.EntityFrameworkCore;
using Policy.Domain.Entities;

namespace Policy.Infrastructure.Persistence
{
    public class PolicyDbContext : DbContext
    {
        public PolicyDbContext(DbContextOptions<PolicyDbContext> options)
            : base(options) { }

        public DbSet<Policy.Domain.Entities.Policy> Policies => Set<Policy.Domain.Entities.Policy>();
        public DbSet<PolicyRule> PolicyRules => Set<PolicyRule>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(PolicyDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
