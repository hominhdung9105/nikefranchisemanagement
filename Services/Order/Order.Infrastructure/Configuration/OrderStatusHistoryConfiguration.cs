using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configuration
{
    public class OrderStatusHistoryConfiguration : IEntityTypeConfiguration<OrderStatusHistory>
    {
        public void Configure(EntityTypeBuilder<OrderStatusHistory> builder)
        {
            builder.ToTable("OrderStatusHistories");

            builder.HasKey(h => h.Id);

            builder.Property(h => h.OrderId)
                .IsRequired();

            builder.Property(h => h.FromStatus)
                .HasConversion<byte>();

            builder.Property(h => h.ToStatus)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(h => h.Note)
                .HasMaxLength(500);

            // Cross-service reference to IAM.Users - no physical FK
            builder.Property(h => h.ChangedBy);

            builder.Property(h => h.ChangedAt)
                .IsRequired();

            // Indexes
            builder.HasIndex(h => h.OrderId);
            builder.HasIndex(h => h.ChangedAt);
        }
    }
}
