using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Order.Domain.Entities;

namespace Order.Infrastructure.Configuration
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems");

            builder.HasKey(ci => ci.Id);

            builder.Property(ci => ci.CartId)
                .IsRequired();

            builder.Property(ci => ci.ProductVariantId)
                .IsRequired();

            builder.Property(ci => ci.Quantity)
                .IsRequired()
                .HasDefaultValue(1);

            builder.Property(ci => ci.CreatedAt)
                .IsRequired();

            builder.Property(ci => ci.UpdatedAt);

            // Indexes
            builder.HasIndex(ci => ci.CartId);
            builder.HasIndex(ci => new { ci.CartId, ci.ProductVariantId })
                .IsUnique(); // A cart should not have duplicate items for the same variant
        }
    }
}
