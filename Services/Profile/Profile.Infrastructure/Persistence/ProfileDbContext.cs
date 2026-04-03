using Microsoft.EntityFrameworkCore;
using Profile.Domain.Entities;

namespace Profile.Infrastructure.Persistence;

public class ProfileDbContext : DbContext
{
    public ProfileDbContext(DbContextOptions<ProfileDbContext> options) : base(options)
    {
    }

    public DbSet<StaffProfile> StaffProfiles => Set<StaffProfile>();
    public DbSet<FranchiseeProfile> FranchiseeProfiles => Set<FranchiseeProfile>();
    public DbSet<SystemProfile> SystemProfiles => Set<SystemProfile>();
    public DbSet<InspectorProfile> InspectorProfiles => Set<InspectorProfile>();
    public DbSet<ConsultantProfile> ConsultantProfiles => Set<ConsultantProfile>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffProfile>(entity =>
        {
            entity.ToTable("StaffProfiles");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.StoreId);
            entity.HasIndex(x => x.FranchiseeId);
        });

        modelBuilder.Entity<FranchiseeProfile>(entity =>
        {
            entity.ToTable("FranchiseeProfiles");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PhoneNumber).HasMaxLength(20);
            entity.Property(x => x.NationalId).HasMaxLength(50);
            entity.HasIndex(x => x.FranchiseeId).IsUnique();
            entity.HasIndex(x => x.StoreId);
        });

        modelBuilder.Entity<SystemProfile>(entity =>
        {
            entity.ToTable("SystemProfiles");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PreferredRegion).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<InspectorProfile>(entity =>
        {
            entity.ToTable("InspectorProfiles");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.Region).HasMaxLength(50).IsRequired();
            entity.HasIndex(x => new { x.Region, x.IsActive });
        });

        modelBuilder.Entity<ConsultantProfile>(entity =>
        {
            entity.ToTable("ConsultantProfiles");
            entity.HasKey(x => x.UserId);
            entity.Property(x => x.Region).HasMaxLength(50).IsRequired();
            entity.HasIndex(x => new { x.Region, x.IsActive });
        });
    }
}



