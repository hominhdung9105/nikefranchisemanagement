using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configuration
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.OrderId)
                .IsRequired();

            // Cross-service reference to Product.ProductVariants - no physical FK
            builder.Property(i => i.ProductVariantId)
                .IsRequired();

            // Snapshot product information
            builder.Property(i => i.ProductId)
                .IsRequired();

            builder.Property(i => i.ProductName)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(i => i.SKU)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(i => i.ImageUrl)
                .HasMaxLength(500);

            builder.Property(i => i.Color)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(i => i.Size)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(i => i.UnitPrice)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(i => i.Quantity)
                .IsRequired();

            builder.Property(i => i.DiscountAmount)
                .HasPrecision(18, 2)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(i => i.SubTotal)
                .HasPrecision(18, 2)
                .IsRequired();

            // Relationships
            builder.HasMany(i => i.ReturnRequestItems)
                .WithOne(r => r.OrderItem)
                .HasForeignKey(r => r.OrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(i => i.OrderId);
            builder.HasIndex(i => i.ProductVariantId);
        }
    }
}
