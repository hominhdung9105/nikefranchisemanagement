using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class FranchiseContractConfiguration : IEntityTypeConfiguration<FranchiseContract>
    {
        public void Configure(EntityTypeBuilder<FranchiseContract> builder)
        {
            builder.ToTable("FranchiseContracts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code).IsRequired().HasMaxLength(50);
            builder.Property(x => x.RoyaltyRate).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.Region).IsRequired().HasMaxLength(200);
            builder.Property(x => x.ContractFileUrl).HasMaxLength(2000);
            builder.Property(x => x.SignedContractFileUrl).HasMaxLength(2000);
            builder.Property(x => x.SigningOtpHash).HasMaxLength(512);
            builder.Property(x => x.OriginalPdfHash).HasMaxLength(256);
            builder.Property(x => x.OriginalPdfFingerprint).HasMaxLength(128);
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();
            builder.Property(x => x.CreatedBy).IsRequired();
            builder.Property(x => x.SigningTokenId).IsRequired();

            builder.Property(x => x.FranchiseeSignatureData).HasMaxLength(4000);
            builder.Property(x => x.AdminSignatureData).HasMaxLength(4000);
            builder.Property(x => x.RejectReason).HasMaxLength(1000);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Status);
            builder.HasIndex(x => x.SigningTokenId).IsUnique();

            // FK to PackageSelection
            builder.HasOne(x => x.PackageSelection)
                .WithOne(x => x.Contract)
                .HasForeignKey<FranchiseContract>(x => x.PackageSelectionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.RoyaltyTransactions)
                .WithOne(x => x.Contract)
                .HasForeignKey(x => x.ContractId);
        }
    }
}
