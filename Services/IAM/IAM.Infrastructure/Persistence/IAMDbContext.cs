using IAM.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Persistence
{
    public class IAMDbContext : DbContext
    {
        public IAMDbContext(DbContextOptions<IAMDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserRole> UserRoles => Set<UserRole>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<EmailOtp> EmailOtps => Set<EmailOtp>();
        public DbSet<FranchiseeProfile> FranchiseeProfiles => Set<FranchiseeProfile>();
        public DbSet<StaffProfile> StaffProfiles => Set<StaffProfile>();
        public DbSet<SystemProfile> SystemProfiles => Set<SystemProfile>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IAMDbContext).Assembly);
            modelBuilder.Ignore<FranchiseeProfile>();
            modelBuilder.Ignore<StaffProfile>();
            modelBuilder.Ignore<SystemProfile>();
            base.OnModelCreating(modelBuilder);
        }
    }
}

