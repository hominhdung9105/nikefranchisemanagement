using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Enums;

namespace Order.Infrastructure.Configuration
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order.Domain.Entities.Order>
    {
        public void Configure(EntityTypeBuilder<Order.Domain.Entities.Order> builder)
        {
            builder.ToTable("Orders");

            builder.HasKey(o => o.Id);

            builder.Property(o => o.Code)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(o => o.Code)
                .IsUnique();

            // Cross-service references - no physical FK
            builder.Property(o => o.CustomerId)
                .IsRequired();

            builder.Property(o => o.StoreId)
                .IsRequired();

            builder.Property(o => o.OrderType)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.Status)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.PaymentMethod)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.PaymentStatus)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(o => o.PaymentTransactionId)
                .HasMaxLength(255);

            builder.Property(o => o.SubTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(o => o.DiscountAmount)
                .HasPrecision(18, 2)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(o => o.TotalAmount)
                .HasPrecision(18, 2)
                .IsRequired();

            // Snapshot shipping address
            builder.Property(o => o.ShipAddressLine)
                .HasMaxLength(255);

            builder.Property(o => o.ShipCity)
                .HasMaxLength(100);

            builder.Property(o => o.ShipPostalCode)
                .HasMaxLength(20);

            builder.Property(o => o.RecipientName)
                .HasMaxLength(100);

            builder.Property(o => o.RecipientPhone)
                .HasMaxLength(20);

            builder.Property(o => o.Note)
                .HasMaxLength(500);

            builder.Property(o => o.CreatedAt)
                .IsRequired();

            builder.Property(o => o.UpdatedAt);

            // Relationships
            builder.HasMany(o => o.OrderItems)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.ReturnRequests)
                .WithOne(r => r.Order)
                .HasForeignKey(r => r.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(o => o.StatusHistories)
                .WithOne(h => h.Order)
                .HasForeignKey(h => h.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            builder.HasIndex(o => o.CustomerId);
            builder.HasIndex(o => o.StoreId);
            builder.HasIndex(o => o.Status);
            builder.HasIndex(o => o.CreatedAt);
            builder.HasIndex(o => new { o.CustomerId, o.Status });
        }
    }
}
