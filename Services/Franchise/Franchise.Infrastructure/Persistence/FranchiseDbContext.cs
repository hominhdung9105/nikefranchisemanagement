using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Persistence
{
    public class FranchiseDbContext : DbContext
    {
        public FranchiseDbContext(DbContextOptions<FranchiseDbContext> options)
            : base(options) { }

        public DbSet<FranchiseApplication> FranchiseApplications => Set<FranchiseApplication>();
        public DbSet<Franchisee> Franchisees => Set<Franchisee>();
        public DbSet<FranchiseContract> FranchiseContracts => Set<FranchiseContract>();
        public DbSet<RoyaltyTransaction> RoyaltyTransactions => Set<RoyaltyTransaction>();
        public DbSet<FranchisePackage> FranchisePackages => Set<FranchisePackage>();
        public DbSet<PackageSelection> PackageSelections => Set<PackageSelection>();
        public DbSet<SiteInspection> SiteInspections => Set<SiteInspection>();
        public DbSet<ConsultationLog> ConsultationLogs => Set<ConsultationLog>();
        public DbSet<ConsultantProfile> ConsultantProfiles => Set<ConsultantProfile>();
        public DbSet<ConstructionProgress> ConstructionProgresses => Set<ConstructionProgress>();
        //public DbSet<Inventory.Domain.Entities.Store> Stores => Set<Inventory.Domain.Entities.Store>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FranchiseDbContext).Assembly);
            modelBuilder.Ignore<ConsultantProfile>();
            base.OnModelCreating(modelBuilder);
        }
    }
}

