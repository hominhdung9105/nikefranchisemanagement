using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Loyalty.Domain.Entities;

namespace Loyalty.Infrastructure.Configuration
{
    public class PointTransactionConfiguration : IEntityTypeConfiguration<PointTransaction>
    {
        public void Configure(EntityTypeBuilder<PointTransaction> builder)
        {
            builder.ToTable("PointTransactions");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.AccountId)
                .IsRequired();

            // Cross-service reference to Order.Orders - no physical FK
            builder.Property(t => t.OrderId);

            builder.Property(t => t.Type)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(t => t.Points)
                .IsRequired();

            builder.Property(t => t.BalanceAfter)
                .IsRequired();

            builder.Property(t => t.Description)
                .HasMaxLength(200);

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(t => t.AccountId);
            builder.HasIndex(t => t.OrderId);
            builder.HasIndex(t => t.Type);
            builder.HasIndex(t => t.CreatedAt);
        }
    }
}
