using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupplyRequest.Domain.Entities;

namespace SupplyRequest.Infrastructure.Configuration
{
    public class SupplyRequestItemConfiguration : IEntityTypeConfiguration<SupplyRequestItem>
    {
        public void Configure(EntityTypeBuilder<SupplyRequestItem> builder)
        {
            builder.ToTable("SupplyRequestItems");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.RequestId)
                .IsRequired();

            // Cross-service reference to Product.ProductVariants - no physical FK
            builder.Property(i => i.ProductVariantId)
                .IsRequired();

            builder.Property(i => i.RequestedQuantity)
                .IsRequired();

            builder.Property(i => i.ApprovedQuantity);

            builder.Property(i => i.Note)
                .HasMaxLength(500);

            // Indexes
            builder.HasIndex(i => i.RequestId);
            builder.HasIndex(i => i.ProductVariantId);
        }
    }
}
