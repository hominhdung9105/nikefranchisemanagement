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
            builder.Property(x => x.Status).IsRequired().HasConversion<int>();
            builder.Property(x => x.CreatedBy).IsRequired();

            builder.HasIndex(x => x.Code).IsUnique();

            builder.HasMany(x => x.RoyaltyTransactions)
                .WithOne(x => x.Contract)
                .HasForeignKey(x => x.ContractId);
        }
    }
}
