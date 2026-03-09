using Franchise.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Franchise.Infrastructure.Configuration
{
    public class RoyaltyTransactionConfiguration : IEntityTypeConfiguration<RoyaltyTransaction>
    {
        public void Configure(EntityTypeBuilder<RoyaltyTransaction> builder)
        {
            builder.ToTable("RoyaltyTransactions");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrderId).IsRequired();
            builder.Property(x => x.OrderAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.RoyaltyRate).IsRequired().HasColumnType("decimal(5,2)");
            builder.Property(x => x.RoyaltyAmount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(x => x.Period).IsRequired().HasMaxLength(10);

            builder.HasIndex(x => new { x.FranchiseeId, x.Period });
        }
    }
}
