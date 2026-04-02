using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class FranchisePackageConfiguration : IEntityTypeConfiguration<FranchisePackage>
    {
        public void Configure(EntityTypeBuilder<FranchisePackage> builder)
        {
            builder.ToTable("FranchisePackages");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(2000);
            builder.Property(x => x.MinArea).IsRequired().HasColumnType("decimal(10,2)");
            builder.Property(x => x.MinCapital).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.FranchiseFee).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.RoyaltyRate).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.ContractDurationMonths).IsRequired();
            builder.Property(x => x.AllowedRegions).IsRequired().HasMaxLength(500).HasDefaultValue("[]");
            builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

            builder.HasIndex(x => x.Name).IsUnique();
            builder.HasIndex(x => x.IsActive);
        }
    }
}
